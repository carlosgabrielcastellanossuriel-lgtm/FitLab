using System.Text;
using System.Text.Json.Serialization;
using FitLab.Api.Auth;
using FitLab.Api.Middleware;
using FitLab.Infraestructura;
using FitLab.Negocio;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// La clave del JWT nunca vive en el repo: se lee de user-secrets o variables de entorno
var jwtClave = builder.Configuration["Jwt:Clave"];
if (string.IsNullOrWhiteSpace(jwtClave))
{
    throw new InvalidOperationException("Falta Jwt:Clave (usa dotnet user-secrets)");
}

var jwtEmisor = builder.Configuration["Jwt:Emisor"] ?? "FitLab";
var jwtAudiencia = builder.Configuration["Jwt:Audiencia"] ?? "FitLab";

// Add services to the container.

// Los enums se serializan/deserializan como texto (sus nombres) en vez de números
builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Definición de seguridad Bearer para poder autorizar desde Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa el token JWT (sin la palabra Bearer)"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Autenticación con JWT: valida emisor, audiencia, firma y expiración
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtEmisor,
            ValidateAudience = true,
            ValidAudience = jwtAudiencia,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtClave)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

// Por defecto todos los endpoints exigen un usuario autenticado
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// Servicio que genera los tokens JWT
builder.Services.AddScoped<TokenServicio>();

// Registra la capa de infraestructura (DbContext, repositorios y unidad de trabajo)
builder.Services.AddInfraestructura(builder.Configuration.GetConnectionString("FitLab")!);

// Registra la capa de negocio (por ahora no registra nada)
builder.Services.AddNegocio();

var app = builder.Build();

// Middleware global de errores: debe ir primero para atrapar fallos de todo el pipeline
app.UseMiddleware<ManejoErroresMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

// Aplica las migraciones pendientes al arrancar la API.
// Se crea un scope porque el DbContext es un servicio "scoped".
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<FitLabDbContext>();
    dbContext.Database.Migrate();

    // Si hay credenciales de administrador en configuración, crea el dueño inicial
    var adminUsuario = builder.Configuration["Admin:Usuario"];
    var adminClave = builder.Configuration["Admin:Clave"];
    if (!string.IsNullOrWhiteSpace(adminUsuario) && !string.IsNullOrWhiteSpace(adminClave))
    {
        var usuarioServicio = scope.ServiceProvider.GetRequiredService<UsuarioServicio>();
        await usuarioServicio.CrearDuenoSiNoExiste(adminUsuario, adminClave);
    }
}

app.Run();
