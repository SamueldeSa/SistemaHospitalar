using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using SistemaHospitalar.Data;
using SistemaHospitalar.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// EF Core
builder.Services.AddDbContext<SistemaHospitalarContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

// AuthN/AuthZ
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Em DEV, desabilite o RequireHttpsMetadata para testes locais via HTTP
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();

        var key = builder.Configuration["Jwt:Key"];
        var issuer = builder.Configuration["Jwt:Issuer"];
        var audience = builder.Configuration["Jwt:Audience"];

        if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience))
            throw new InvalidOperationException("Configuração JWT ausente em appsettings (Jwt:Key, Jwt:Issuer, Jwt:Audience).");

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

/*
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Em DEV, não exigir HTTPS no metadata do token
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        options.SaveToken = true;

        var issuer = builder.Configuration["Jwt:Issuer"];
        var audience = builder.Configuration["Jwt:Audience"];
        var key = builder.Configuration["Jwt:Key"];

        if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience) || string.IsNullOrWhiteSpace(key))
            throw new InvalidOperationException("Config JWT ausente (Issuer/Audience/Key).");

        options.TokenValidationParameters = new TokenValidationParameters
        {
            // ?? Primeiro passo: solte validações pra detectar onde está falhando
            //    1) rode com ValidateIssuer/Audience = false
            //    2) se funcionar, ative um por vez para descobrir qual que quebra
            ValidateIssuer = false,     // <— TEMPORÁRIO
            ValidateAudience = false,   // <— TEMPORÁRIO

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            ValidateLifetime = true,

            // Se o relógio do sistema estiver 1–2 min diferente, ClockSkew = 0 dá 401.
            // Aumente para diagnosticar; depois pode reduzir.
            ClockSkew = TimeSpan.FromMinutes(2),

            // Se você já quiser testar com validação ligada, troque para:
            // ValidateIssuer = true, ValidIssuer = issuer,
            // ValidateAudience = true, ValidAudience = audience,
        };

        // ?? Logs detalhados do pipeline de autenticação
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"[JWT] AuthenticationFailed: {context.Exception.Message}");
                if (context.Exception.InnerException != null)
                    Console.WriteLine($"[JWT] Inner: {context.Exception.InnerException.Message}");
                return Task.CompletedTask;
            },
            OnChallenge = context =>
            {
                Console.WriteLine($"[JWT] Challenge: {context.Error} - {context.ErrorDescription}");
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                Console.WriteLine("[JWT] TokenValidated ok.");
                return Task.CompletedTask;
            }
        };
    });
*/


builder.Services.AddAuthorization();

// Swagger + JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SistemaHospitalar API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira: Bearer {seu_token_jwt}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// Services
builder.Services.AddScoped<JwtTokenService>();

// (Opcional) CORS para front local
// builder.Services.AddCors(opt => opt.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// app.UseCors(); // se ativar CORS acima

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
