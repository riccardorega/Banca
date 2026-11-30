using Banca.Transazioni.Business.Abstraction;
using Banca.Transazioni.Shared;
using Microsoft.AspNetCore.Mvc;
using Polly.Timeout;

namespace Banca.Transazioni.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class BonificiController(IBusiness business, ILogger<BonificiController> logger) : ControllerBase
{
    [HttpPost (Name = "CreaBonifico") ]
     public async Task<IActionResult> CreaBonifico(InsertBonificoDto dto)
    {
        
        try
        {
            await business.CreaBonificoAsync(dto);
            return Ok();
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

    

    
}
