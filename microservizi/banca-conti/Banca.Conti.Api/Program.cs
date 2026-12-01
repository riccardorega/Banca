using Banca.Conti.Business;
using Banca.Conti.Business.Abstraction;
using Banca.Conti.Business.Kafka;
using Banca.Conti.Business.Kafka.MessageHandlers;
using Banca.Conti.Business.Profiles;
using Banca.Conti.Repository;
using Banca.Conti.Repository.Abstraction;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Utility.Kafka.Abstractions.Clients;
using Utility.Kafka.Clients;

var builder = WebApplication.CreateBuilder(args);

// Configurazione Database EF Core (BancaContiDb)
var connectionString = builder.Configuration.GetConnectionString("BancaContiDb")
    ?? throw new InvalidOperationException("Connection string 'BancaContiDb' non trovata nella configurazione.");

builder.Services.AddDbContext<ContiDbContext>(options =>
    options.UseSqlServer(connectionString));

// Registrazione Dependency Injection per Repository e Business
builder.Services.AddScoped<IRepository, Repository>();
builder.Services.AddScoped<IBusiness, Business>();

builder.Services.AddAutoMapper(typeof(AssemblyMarker));

builder.Services.AddKafkaConsumerService<KafkaTopicsInput, MessageHandlerFactory>(builder.Configuration);
builder.Services.Configure<KafkaProducerClientOptions>(
    builder.Configuration.GetSection(KafkaProducerClientOptions.SectionName));
builder.Services.AddSingleton<IProducerClient<string, string>, ProducerClient>();// Registrazione Controller
builder.Services.AddControllers();

// Configurazione Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger disponibile sia in Development sia in ambiente Docker/produzione
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Banca.Conti.Api v1");
    options.RoutePrefix = string.Empty; // Swagger UI disponibile alla root "/"
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
