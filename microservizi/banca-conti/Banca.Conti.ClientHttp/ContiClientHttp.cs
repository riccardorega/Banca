using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Banca.Conti.ClientHttp.Abstraction;
using Banca.Conti.Shared;
using Microsoft.Extensions.Logging;

namespace Banca.Conti.ClientHttp;

/// <summary>
/// Implementazione concreta del client HTTP tipizzato per il microservizio Banca.Conti.
/// Invia richieste HTTP sincrone verso l'endpoint di verifica bonifico e consultazione conti.
/// </summary>
public class ContiClientHttp(HttpClient httpClient, ILogger<ContiClientHttp> logger) : IContiClient
{

    public async Task<ContoDto?> GetContoAsync(
        string iban,
        CancellationToken cancellationToken = default)
    {
        var normalizedIban = Uri.EscapeDataString(iban.Trim().ToUpperInvariant());
        var response = await httpClient.GetAsync($"api/conti/{normalizedIban}", cancellationToken);
        return await response.EnsureSuccessStatusCode().Content.ReadFromJsonAsync<ContoDto?>(cancellationToken: cancellationToken);
    }
}
