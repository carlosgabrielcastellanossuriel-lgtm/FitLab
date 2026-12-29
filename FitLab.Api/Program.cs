using System.Text.Json.Serialization;
using FitLab.Api.Middleware;
using FitLab.Infraestructura;
using FitLab.Negocio;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Los enums se serializan/deserializan como texto (sus nombres) en vez de números
builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

app.UseAuthorization();

app.MapControllers();

// Aplica las migraciones pendientes al arrancar la API.
// Se crea un scope porque el DbContext es un servicio "scoped".
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<FitLabDbContext>();
    dbContext.Database.Migrate();
}

app.Run();
