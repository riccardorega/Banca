using Banca.Conti.ClientHttp;
using Banca.Conti.ClientHttp.Abstraction;
using Banca.Transazioni.Business;
using Banca.Transazioni.Business.Abstraction;
using Banca.Transazioni.Repository;
using Banca.Transazioni.Repository.Abstraction;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http.Resilience;
using Polly;

var builder = WebApplication.CreateBuilder(args);

// Configurazione Database EF Core (BancaTransazioniDb)
var connectionString = builder.Configuration.GetConnectionString("BancaTransazioniDb")
    ?? throw new InvalidOperationException("Connection string 'BancaTransazioniDb' non trovata nella configurazione.");

builder.Services.AddDbContext<TransazioniDbContext>(options =>
    options.UseSqlServer(connectionString));

// Registrazione Dependency Injection per Repository e Business
builder.Services.AddScoped<ITransazioniRepository, TransazioniRepository>();
builder.Services.AddScoped<IBonificiBusiness, BonificiBusiness>();

// Registrazione Typed HttpClient per IContiClient da Banca.Conti.ClientHttp
builder.Services.AddBancaContiClient(builder.Configuration);

// Configurazione della policy di resilienza per IContiClient (Modulo 4 - Sezione 5)
builder.Services.AddHttpClient<IContiClient, ContiClientHttp>()
    .AddResilienceHandler("conti-resilience", pipelineBuilder =>
    {
        // Limite massimo complessivo totale comprensivo dei ritentativi (8 secondi)
        pipelineBuilder.AddTimeout(TimeSpan.FromSeconds(8));

        // Retry Policy: massimo 2 ritentativi automatici con breve backoff su errori transitori di rete e 5xx/408
        pipelineBuilder.AddRetry(new HttpRetryStrategyOptions
        {
            MaxRetryAttempts = 2,
            Delay = TimeSpan.FromMilliseconds(500),
            BackoffType = DelayBackoffType.Constant
        });

        // Timeout per singolo tentativo: breve (3 secondi)
        pipelineBuilder.AddTimeout(TimeSpan.FromSeconds(3));
    });

// Registrazione Controller
builder.Services.AddControllers();

// Configurazione Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger UI disponibile sia in sviluppo che in produzione/Docker alla root
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Banca.Transazioni.Api v1");
    options.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
