
using Banca.Conti.Business.Abstraction;
using Banca.Conti.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Banca.Conti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ContiController(IBusiness business, ILogger<ContiController> logger) : ControllerBase
{
    /// <summary>
    /// Apre un nuovo conto corrente per un cliente esistente.
    /// </summary>
    /// <param name="dto">Dati del conto da aprire (IBAN, Importo iniziale, Codice Fiscale del cliente).</param>
    /// <param name="cancellationToken">Token di cancellazione.</param>
    /// <returns>Dettagli del conto creato.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ContoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ApriConto([FromBody] ApriContoDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var contoDto = new ContoDto
        {
            Iban = dto.Iban,
            Importo = dto.Importo,
            CodiceFiscaleCliente = dto.CodiceFiscaleCliente
        };

        try
        {
            await business.ApriContoAsync(contoDto, cancellationToken);
            return CreatedAtAction(nameof(GetConto), new { iban = contoDto.Iban }, contoDto);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Errore di validazione apertura conto: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            logger.LogWarning(ex, "Cliente non trovato per apertura conto: {Message}", ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Conflitto apertura conto: {Message}", ex.Message);
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Restituisce i dettagli e il saldo attuale di un conto dato il suo IBAN.
    /// </summary>
    /// <param name="iban">Codice IBAN del conto cercato.</param>
    /// <param name="cancellationToken">Token di cancellazione.</param>
    /// <returns>Dettagli e saldo del conto se trovato, altrimenti 404.</returns>
    [HttpGet("{iban}")]
    [ProducesResponseType(typeof(ContoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetConto(string iban, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(iban))
        {
            return BadRequest(new { message = "L'IBAN non può essere vuoto." });
        }

        var conto = await business.GetContoAsync(iban, cancellationToken);
        if (conto == null)
        {
            logger.LogInformation("Conto con IBAN {Iban} non trovato", iban);
            return NotFound(new { message = $"Conto con IBAN '{iban}' non trovato." });
        }

        return Ok(conto);
    }

    
}
