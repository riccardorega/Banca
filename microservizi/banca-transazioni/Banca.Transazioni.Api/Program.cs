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

builder.Services.AddDbContext<BonificiDbContext>(options => options.UseSqlServer("name=ConnectionStrings:BancaTransazioniDb"));

builder.Services.AddScoped<IRepository, Repository>();
builder.Services.AddScoped<IBusiness, Business>();

builder.Services.AddBancaContiClient(builder.Configuration);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();