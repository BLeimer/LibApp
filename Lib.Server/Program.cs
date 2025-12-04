using Scalar.AspNetCore;
using Lib.Data;
using Lib.Server;
using Microsoft.AspNetCore.Builder;


var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 1. Configurar OpenAPI (Generador del JSON)
builder.Services.AddOpenApi();

// 2. Configurar Autenticación JWT (Básico)
builder.Services.AddAuthentication().AddJwtBearer();
builder.Services.AddAuthorization();

// Add services to the container.
builder.Services.AddControllers();

//Extensions
builder.Services.SetupServices(connectionString!);
builder.Services.SetupServerServices();




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// 4. Activar autenticación antes de los controladores
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
