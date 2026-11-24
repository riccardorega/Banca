namespace Banca.Conti.ClientHttp.DependencyInjection;

/// <summary>
/// Opzioni di configurazione per il client HTTP verso il microservizio Banca.Conti.
/// </summary>
public class BancaContiClientOptions
{
    /// <summary>
    /// Nome della sezione nei file di configurazione appsettings.json (es. "ContiClient").
    /// </summary>
    public const string SectionName = "ContiClient";

    /// <summary>
    /// URL di base del microservizio Banca.Conti (es. "http://banca.conti.api:8080").
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// Timeout in secondi per le richieste HTTP sincrone (default: 5 secondi).
    /// Un timeout breve evita il blocco del microservizio chiamante.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 5;
}
