using EcoCiclo.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configuracao: appsettings.json + appsettings.{Ambiente}.json + variaveis de ambiente
// (ex.: ConnectionStrings__Oracle, Jwt__Secret). Senhas ficam so nas variaveis de ambiente.

builder.Services.AddDbContext<AppDbContext>(o => o.UseOracle(
    builder.Configuration.GetConnectionString("Oracle"),
    // O Oracle da FIAP e 19c: o SQL gerado nao pode usar recursos de versoes mais novas
    oracle => oracle.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19)));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EcoCiclo API",
        Version = "v1",
        Description = "Gestao de residuos e reciclagem: pontos de coleta, descartes, carteira de EcoMoedas e indicadores ESG."
    });

    // Botao "Authorize" no Swagger: cole o token JWT devolvido pelo login
    var esquema = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Token JWT obtido em POST /api/auth/login",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    c.AddSecurityDefinition("Bearer", esquema);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement { [esquema] = Array.Empty<string>() });
});
builder.Services.AddHealthChecks();

var app = builder.Build();

// Swagger ligado em todos os ambientes para facilitar a avaliacao (inclusive no Docker)
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// Permite que o projeto de testes use WebApplicationFactory<Program>
public partial class Program { }
