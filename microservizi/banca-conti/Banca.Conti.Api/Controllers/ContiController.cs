
using Banca.Conti.Business.Abstraction;
using Banca.Conti.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Banca.Conti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ContiController(IBusiness business, ILogger<ContiController> logger) : ControllerBase
{
    
   
    [HttpPost(Name = "Apriconto")]
    public async Task<IActionResult> ApriConto(ContoDto dto)
    {
        

        var contoDto = new ContoDto
        {
            Iban = dto.Iban,
            Importo = dto.Importo,
            CodiceFiscaleCliente = dto.CodiceFiscaleCliente
        };

        try
        {
            await business.ApriContoAsync(contoDto);
            return CreatedAtAction(nameof(GetConto), new { iban = contoDto.Iban }, contoDto);
        }
        catch (ArgumentException ex)
        {
            
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            
            return Conflict(new { message = ex.Message });
        }
    }

    
    [HttpGet(Name = "leggi conto")]
    
    public async Task<IActionResult> GetConto(string iban)
    {
        if (string.IsNullOrWhiteSpace(iban))
        {
            return BadRequest(new { message = "L'IBAN non può essere vuoto." });
        }

        var conto = await business.GetContoAsync(iban);
        if (conto == null)
        {
            
            return NotFound(new { message = $"Conto con IBAN '{iban}' non trovato." });
        }

        return Ok(conto);
    }

    
}
