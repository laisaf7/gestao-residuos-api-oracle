using System.Globalization;
using System.Text.Json.Serialization;
using EcoCiclo.Api.Data;
using EcoCiclo.Api.Services;
using EcoCiclo.Api.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configuracao: appsettings.json + appsettings.{Ambiente}.json + variaveis de ambiente
// (ex.: ConnectionStrings__Oracle, Jwt__Secret). Senhas ficam so nas variaveis de ambiente.

builder.Services.AddDbContext<AppDbContext>(o => o.UseOracle(
    builder.Configuration.GetConnectionString("Oracle"),
    // O Oracle da FIAP e 19c: o SQL gerado nao pode usar recursos de versoes mais novas
    oracle => oracle.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19)));

// JWT: o Secret vem de variavel de ambiente (Jwt__Secret), com 32+ caracteres para HS256
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
// Em desenvolvimento (dotnet ef, testes), sem Secret usa um aleatorio: tokens valem so ate reiniciar
if (string.IsNullOrWhiteSpace(jwt.Secret) && builder.Environment.IsDevelopment())
    jwt.Secret = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(48));
if (string.IsNullOrWhiteSpace(jwt.Secret) || jwt.Secret.Length < 32)
    throw new InvalidOperationException("Defina Jwt__Secret (variavel de ambiente) com pelo menos 32 caracteres.");
builder.Services.AddSingleton(jwt);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false; // mantem "sub" e "role" como estao no token
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromMinutes(1),
        ValidIssuer = jwt.Issuer,
        ValidAudience = jwt.Audience,
        IssuerSigningKey = jwt.Chave(),
        NameClaimType = "sub",
        RoleClaimType = "role",
    };
});
// Tudo exige login, menos o que tiver [AllowAnonymous] (login e /health)
builder.Services.AddAuthorization(o =>
    o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

builder.Services.AddScoped<TipoResiduoService>();
builder.Services.AddScoped<PontoColetaService>();
// Integracao externa: timeout curto para um ViaCEP lento nao travar o cadastro do ponto
builder.Services.AddHttpClient<ViaCepService>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["ViaCep:Url"] ?? "https://viacep.com.br/ws/");
    c.Timeout = TimeSpan.FromSeconds(5);
});
builder.Services.AddScoped<DescarteService>();
builder.Services.AddScoped<ColetaService>();
builder.Services.AddScoped<NotificacaoService>();
builder.Services.AddScoped<CarteiraService>();
builder.Services.AddScoped<IndicadorService>();
builder.Services.AddScoped<AuthService>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<TratadorDeExcecoes>();

// Enums como texto no JSON ("ALERTA" em vez de 1)
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    // Entrada invalida: 400 ProblemDetails com a lista de campos (ver RespostaValidacao)
    .ConfigureApiBehaviorOptions(o => o.InvalidModelStateResponseFactory = RespostaValidacao.Criar);

// FluentValidation: validadores em Validators/, rodam antes de cada action.
// DataAnnotations desligado para as regras ficarem num lugar so.
builder.Services.AddFluentValidationAutoValidation(o => o.DisableDataAnnotationsValidation = true);
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("pt-BR");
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

// No Docker (Database__MigrarNaSubida=true) aplica as migracoes, inclusive os dados de exemplo, antes de atender
if (app.Configuration.GetValue<bool>("Database:MigrarNaSubida"))
{
    using var escopo = app.Services.CreateScope();
    escopo.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.UseExceptionHandler();
// 401/403/404 sem corpo (ex.: barrados pelo JWT) viram JSON ProblemDetails
app.UseStatusCodePages();

// Swagger ligado em todos os ambientes para facilitar a avaliacao (inclusive no Docker)
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();

app.Run();

// Permite que o projeto de testes use WebApplicationFactory<Program>
public partial class Program { }
