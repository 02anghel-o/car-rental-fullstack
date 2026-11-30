using System.Text;
using CarRental.API.Datos;
using CarRental.API.Entidades;
using CarRental.API.Servicios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var cadenaConexion = builder.Configuration.GetConnectionString("ConexionSql");
builder.Services.AddDbContext<ContextoBaseDatos>(opciones =>
    opciones.UseSqlite(cadenaConexion));

builder.Services.AddScoped<ServicioAuth>();
builder.Services.AddScoped<ServicioVehiculos>();
builder.Services.AddScoped<ServicioAlquileres>();

var claveSecreta = builder.Configuration["Jwt:ClaveSecreta"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Emisor"],
            ValidAudience = builder.Configuration["Jwt:Audiencia"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveSecreta))
        };
    });

builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy("PoliticaNextJs", politica =>
    {
        politica.WithOrigins("http://localhost:3000")
                .AllowAnyHeader()
                .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ContextoBaseDatos>();
    db.Database.EnsureCreated();

    if (!db.Vehiculos.Any())
    {
        db.Vehiculos.AddRange(
            new Vehiculo { Marca = "Toyota", Modelo = "Corolla", Placa = "ABC-123", TarifaDiaria = 45, AnioFabricacion = 2024 },
            new Vehiculo { Marca = "Hyundai", Modelo = "Tucson", Placa = "XYZ-789", TarifaDiaria = 65, AnioFabricacion = 2025 },
            new Vehiculo { Marca = "Kia", Modelo = "Sportage", Placa = "LMN-456", TarifaDiaria = 60, AnioFabricacion = 2023 }
        );
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("PoliticaNextJs");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();