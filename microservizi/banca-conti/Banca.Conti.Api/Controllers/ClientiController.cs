using Banca.Conti.Business.Abstraction;
using Banca.Conti.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Banca.Conti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientiController(IBusiness business, ILogger<ClientiController> logger) : ControllerBase
{
    /// <summary>
    /// Registra un nuovo cliente nel sistema.
    /// </summary>
    /// <param name="dto">Dati anagrafici del cliente da registrare.</param>
    /// <param name="cancellationToken">Token di cancellazione.</param>
    /// <returns>Dettagli del cliente creato.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreaCliente([FromBody] ClienteDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            await business.CreaClienteAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetCliente), new { codiceFiscale = dto.CodiceFiscale }, dto);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Errore di validazione creazione cliente: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Conflitto creazione cliente: {Message}", ex.Message);
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Restituisce i dati anagrafici di un singolo cliente tramite codice fiscale.
    /// </summary>
    /// <param name="codiceFiscale">Codice fiscale del cliente cercato.</param>
    /// <param name="cancellationToken">Token di cancellazione.</param>
    /// <returns>Dati del cliente se trovato, altrimenti 404.</returns>
    [HttpGet("{codiceFiscale}")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCliente(string codiceFiscale, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(codiceFiscale))
        {
            return BadRequest(new { message = "Il codice fiscale non può essere vuoto." });
        }

        var cliente = await business.GetClienteAsync(codiceFiscale, cancellationToken);
        if (cliente == null)
        {
            logger.LogInformation("Cliente con codice fiscale {CodiceFiscale} non trovato", codiceFiscale);
            return NotFound(new { message = $"Cliente con codice fiscale '{codiceFiscale}' non trovato." });
        }

        return Ok(cliente);
    }
}
