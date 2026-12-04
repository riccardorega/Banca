using Banca.Conti.Business.Abstraction;
using Banca.Conti.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Banca.Conti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientiController(IBusiness business, ILogger<ClientiController> logger) : ControllerBase
{
    
    [HttpPost(Name = "CreaCliente")]
    public async Task<IActionResult> CreaCliente(ClienteDto dto)
    {
        

        try
        {
            await business.CreaClienteAsync(dto);
            return Ok();
        }
        catch (ArgumentException ex)
        {
            
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            
            return Conflict(new { message = ex.Message });
        }
    }

    
    [HttpGet(Name = "leggi cliente")]
   
    public async Task<IActionResult> GetCliente(string codiceFiscale)
    {
        if (string.IsNullOrWhiteSpace(codiceFiscale))
        {
            return BadRequest(new { message = "Il codice fiscale non può essere vuoto." });
        }

        var cliente = await business.GetClienteAsync(codiceFiscale);
        if (cliente == null)
        {
            
            return NotFound(new { message = $"Cliente con codice fiscale '{codiceFiscale}' non trovato." });
        }

        return Ok(cliente);
    }
}
