using System.Net;
using System.Text.Json;
using Banca.Conti.ClientHttp.Abstraction;
using Banca.Conti.Shared;
using Banca.Transazioni.Business.Abstraction;
using Banca.Transazioni.Repository.Abstraction;
using Banca.Transazioni.Repository.Model;
using Banca.Transazioni.Shared;
using Microsoft.Extensions.Logging;
using Utility.Kafka.Constants;
using Utility.Kafka.Messages;

namespace Banca.Transazioni.Business;

/// <summary>
/// Implementazione della logica di business dei bonifici:
/// - Validazione formale iniziale (3.1)
/// - Verifica sincrona tramite IContiClient (3.2)
/// - Generazione GUID e persistenza atomica transactional outbox (3.3)
/// - Consultazione bonifico per id e storico per iban
/// </summary>
public class BonificiBusiness(
    ITransazioniRepository repository,
    IContiClient contiClient,
    ILogger<BonificiBusiness> logger) : IBonificiBusiness
{
    public async Task<BonificoDto> CreaBonificoAsync(CreaBonificoDto dto, CancellationToken cancellationToken = default)
    {
        

        


        var ibanOrigine = dto.IbanOrigine.Trim().ToUpperInvariant();
        var ibanDestinazione = dto.IbanDestinazione.Trim().ToUpperInvariant();

        

        if (dto.Importo <= 0)
        {
            throw new ArgumentException("L'importo del bonifico deve essere strettamente maggiore di zero.", nameof(dto.Importo));
        }

        

        // 3.2 Verifica Sincrona tramite IContiClient (Doppia Chiamata GET)
        // 1. Verifica Conto Ordinante (IbanOrigine)
        var contoOrigine = await VerificaContoAsync(ibanOrigine, "ordinante", cancellationToken);
        if (contoOrigine == null)
        {
           
            throw new KeyNotFoundException($"Il conto ordinante con IBAN '{ibanOrigine}' non esiste.");
        }

        if (contoOrigine.Importo < dto.Importo)
        {
            logger.LogWarning("Saldo insufficiente sul conto ordinante {IbanOrigine}. Saldo: {Saldo}, Richiesto: {Importo}",
                ibanOrigine, contoOrigine.Importo, dto.Importo);
            throw new InvalidOperationException(
                $"Saldo insufficiente sul conto ordinante '{ibanOrigine}'. Saldo disponibile: {contoOrigine.Importo:N2}, Importo richiesto: {dto.Importo:N2}.");
        }

        // 2. Verifica Conto Beneficiario (IbanDestinazione)
        var contoDestinazione = await VerificaContoAsync(ibanDestinazione, "beneficiario", cancellationToken);
        if (contoDestinazione == null)
        {
            logger.LogWarning("Conto beneficiario {IbanDestinazione} non trovato", ibanDestinazione);
            throw new KeyNotFoundException($"Il conto beneficiario con IBAN '{ibanDestinazione}' non esiste.");
        }

        // 3.3 Persistenza Atomica (Transactional Outbox)
        var bonificoId = Guid.NewGuid();

        var bonifico = new Bonifico
        {
            Id = bonificoId,
            IbanOrigine = ibanOrigine,
            IbanDestinazione = ibanDestinazione,
            Importo = dto.Importo,
            Causale = dto.Causale.Trim(),
            Stato = StatiBonifico.InElaborazione
        };

        /*var richiestaEvento = new RichiestaEsecuzioneBonificoEvent
        {
            Id = bonificoId,
            IbanOrigine = ibanOrigine,
            IbanDestinazione = ibanDestinazione,
            Importo = dto.Importo,
            Causale = dto.Causale.Trim(),
            DataRichiesta = DateTime.UtcNow
        };*/

        var opMessage = new OperationMessage<Bonifico>
        {
            Operation = Operations.Insert,
            Dto = bonifico
        };

        var jsonPayload = JsonSerializer.Serialize(opMessage);

        var outboxRecord = new TransactionalOutboxRecord
        {
            Tabella = "Bonifici",
            RecordId = bonificoId.ToString(),
            Messaggio = jsonPayload
        };

        await repository.InserisciBonificoConOutboxAsync(bonifico, outboxRecord, cancellationToken);
        logger.LogInformation("Bonifico {BonificoId} creato in stato {Stato} con relativo record Outbox",
            bonificoId, bonifico.Stato);

        return new BonificoDto
        {
            Id = bonifico.Id,
            IbanOrigine = bonifico.IbanOrigine,
            IbanDestinazione = bonifico.IbanDestinazione,
            Importo = bonifico.Importo,
            Causale = bonifico.Causale,
            Stato = bonifico.Stato
        };
    }

    public async Task<BonificoDto?> GetBonificoByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var bonifico = await repository.GetBonificoByIdAsync(id, cancellationToken);
        if (bonifico == null)
        {
            return null;
        }

        return new BonificoDto
        {
            Id = bonifico.Id,
            IbanOrigine = bonifico.IbanOrigine,
            IbanDestinazione = bonifico.IbanDestinazione,
            Importo = bonifico.Importo,
            Causale = bonifico.Causale,
            Stato = bonifico.Stato
        };
    }

    public async Task<IEnumerable<BonificoDto>> GetBonificiByIbanAsync(string iban, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(iban))
        {
            return [];
        }

        var bonifici = await repository.GetBonificiByIbanAsync(iban, cancellationToken);
        return bonifici.Select(b => new BonificoDto
        {
            Id = b.Id,
            IbanOrigine = b.IbanOrigine,
            IbanDestinazione = b.IbanDestinazione,
            Importo = b.Importo,
            Causale = b.Causale,
            Stato = b.Stato
        });
    }

    private async Task<ContoDto?> VerificaContoAsync(string iban, string ruoloConto, CancellationToken cancellationToken)
    {
        try
        {
            return await contiClient.GetContoAsync(iban, cancellationToken);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        catch (HttpRequestException ex)
        {
            return null;
        }
        catch (Exception ex) when (ex is TimeoutException || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            return null;
        }
    }
}
