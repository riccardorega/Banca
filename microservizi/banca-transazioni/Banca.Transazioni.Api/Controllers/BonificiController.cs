using Banca.Transazioni.Business.Abstraction;
using Banca.Transazioni.Shared;
using Microsoft.AspNetCore.Mvc;
using Polly.Timeout;

namespace Banca.Transazioni.Api.Controllers;

/// <summary>
/// Controller REST per la gestione e consultazione dei bonifici.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class BonificiController(IBonificiBusiness business, ILogger<BonificiController> logger) : ControllerBase
{
    /// <summary>
    /// Valida via HTTP i conti coinvolti, registra il bonifico in stato InElaborazione
    /// e accoda l'evento in TransactionalOutbox in transazione atomica.
    /// </summary>
    /// <param name="dto">Dati del bonifico da creare.</param>
    /// <param name="cancellationToken">Token di cancellazione.</param>
    /// <returns>Dettagli del bonifico creato con ID univoco e stato InElaborazione.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(BonificoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> CreaBonifico([FromBody] CreaBonificoDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var bonifico = await business.CreaBonificoAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetBonificoById), new { id = bonifico.Id }, bonifico);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Errore di validazione bonifico: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            logger.LogWarning(ex, "Conto non trovato per bonifico: {Message}", ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Operazione non valida per bonifico (es. saldo insufficiente): {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        
        catch (TimeoutRejectedException ex)
        {
            logger.LogError(ex, "Timeout policy verso Microservizio Conti");
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { message = "Timeout durante la comunicazione con il microservizio Conti." });
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Errore di rete verso Microservizio Conti: {Message}", ex.Message);
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { message = "Il microservizio Conti non è al momento raggiungibile." });
        }
    }

    /// <summary>
    /// Restituisce i dettagli completi e lo stato attuale di un singolo bonifico tramite identificativo univoco (GUID).
    /// </summary>
    /// <param name="id">GUID univoco del bonifico.</param>
    /// <param name="cancellationToken">Token di cancellazione.</param>
    /// <returns>Dettagli del bonifico se presente, altrimenti 404 Not Found.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BonificoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBonificoById(Guid id, CancellationToken cancellationToken)
    {
        var bonifico = await business.GetBonificoByIdAsync(id, cancellationToken);
        if (bonifico == null)
        {
            logger.LogInformation("Bonifico con ID {BonificoId} non trovato", id);
            return NotFound(new { message = $"Bonifico con ID '{id}' non trovato." });
        }

        return Ok(bonifico);
    }

    /// <summary>
    /// Restituisce lo storico dei bonifici associati a un dato IBAN (come ordinante o beneficiario).
    /// </summary>
    /// <param name="iban">IBAN del conto da consultare.</param>
    /// <param name="cancellationToken">Token di cancellazione.</param>
    /// <returns>Elenco dei bonifici.</returns>
    [HttpGet("iban/{iban}")]
    [ProducesResponseType(typeof(IEnumerable<BonificoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetBonificiByIban(string iban, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(iban))
        {
            return BadRequest(new { message = "L'IBAN non può essere vuoto." });
        }

        var bonifici = await business.GetBonificiByIbanAsync(iban, cancellationToken);
        return Ok(bonifici);
    }

    /// <summary>
    /// Endpoint alternativo per la ricerca dei bonifici con query parameter (?iban=...).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<BonificoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBonifici([FromQuery] string? iban, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(iban))
        {
            return Ok(Enumerable.Empty<BonificoDto>());
        }

        var bonifici = await business.GetBonificiByIbanAsync(iban, cancellationToken);
        return Ok(bonifici);
    }
}
