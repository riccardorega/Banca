using Banca.Conti.ClientHttp;
using Banca.Conti.ClientHttp.Abstraction;
using Banca.Conti.ClientHttp.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Metodi di estensione per la registrazione di <see cref="IContiClient"/> nel container di Dependency Injection.
/// </summary>
public static class BancaContiClientExtensions
{
    /// <summary>
    /// Registra il client HTTP tipizzato <see cref="IContiClient"/> (<see cref="ContiClientHttp"/>)
    /// leggendo la configurazione da <paramref name="configuration"/> tramite la sezione specificata (default: "ContiClient").
    /// </summary>
    /// <param name="services">Collezione dei servizi DI.</param>
    /// <param name="configuration">Configurazione dell'applicazione.</param>
    /// <param name="sectionName">Nome della sezione di configurazione (default: "ContiClient").</param>
    /// <returns>La collezione dei servizi per il concatenamento.</returns>
    public static IServiceCollection AddBancaContiClient(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName = BancaContiClientOptions.SectionName)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(sectionName);
        services.Configure<BancaContiClientOptions>(section);

        services.AddHttpClient<IContiClient, ContiClientHttp>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<BancaContiClientOptions>>().Value;
            ConfigureHttpClient(client, options);
        });

        return services;
    }

    /// <summary>
    /// Registra il client HTTP tipizzato <see cref="IContiClient"/> (<see cref="ContiClientHttp"/>)
    /// applicando il delegato di configurazione opzioni specificato.
    /// </summary>
    /// <param name="services">Collezione dei servizi DI.</param>
    /// <param name="configureOptions">Azione per configurare <see cref="BancaContiClientOptions"/>.</param>
    /// <returns>La collezione dei servizi per il concatenamento.</returns>
    public static IServiceCollection AddBancaContiClient(
        this IServiceCollection services,
        Action<BancaContiClientOptions> configureOptions)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configureOptions);

        services.Configure(configureOptions);

        services.AddHttpClient<IContiClient, ContiClientHttp>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<BancaContiClientOptions>>().Value;
            ConfigureHttpClient(client, options);
        });

        return services;
    }

    /// <summary>
    /// Registra il client HTTP tipizzato <see cref="IContiClient"/> specificando direttamente URL di base e timeout opzionale.
    /// </summary>
    /// <param name="services">Collezione dei servizi DI.</param>
    /// <param name="baseUrl">URL di base delle API di Banca.Conti.</param>
    /// <param name="timeoutSeconds">Timeout in secondi (default: 5).</param>
    /// <returns>La collezione dei servizi per il concatenamento.</returns>
    public static IServiceCollection AddBancaContiClient(
        this IServiceCollection services,
        string baseUrl,
        int timeoutSeconds = 5)
    {
        ArgumentNullException.ThrowIfNull(services);

        return services.AddBancaContiClient(options =>
        {
            options.BaseUrl = baseUrl;
            options.TimeoutSeconds = timeoutSeconds;
        });
    }

    private static void ConfigureHttpClient(HttpClient client, BancaContiClientOptions options)
    {
        if (!string.IsNullOrWhiteSpace(options.BaseUrl))
        {
            var baseUrl = options.BaseUrl.EndsWith('/') ? options.BaseUrl : $"{options.BaseUrl}/";
            client.BaseAddress = new Uri(baseUrl);
        }

        var timeout = options.TimeoutSeconds > 0 ? options.TimeoutSeconds : 5;
        client.Timeout = TimeSpan.FromSeconds(timeout);
    }
}
