using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using VeterinariaAPI.Data;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Services;



Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Diagnóstico temporal de EF Core: permite identificar la sentencia que queda esperando.
// Los valores de parámetros solo se habilitan en desarrollo.
builder.Logging.AddFilter(
    "Microsoft.EntityFrameworkCore.Database.Command",
    LogLevel.Information);

// 1. Servicios básicos y controladores
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 2. Configuración de JWT (Autenticación)
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Falta configurar Jwt:Key.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

// 3. Cadena de conexión y DbContext
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "No se encontró la cadena de conexión DefaultConnection en appsettings.json."
    );
}

builder.Services.AddDbContext<VeterinariaContext>(options =>
{
    options
        .UseMySQL(connectionString)
        .EnableDetailedErrors();

    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
    }
});

// 4. Inyección de dependencias (Repositorios y Servicios)
builder.Services.AddScoped<ClienteRepository>();
builder.Services.AddScoped<ClienteService>();

builder.Services.AddScoped<MascotaRepository>();
builder.Services.AddScoped<MascotaService>();

builder.Services.AddScoped<EmpleadoRepository>();
builder.Services.AddScoped<EmpleadoService>();

builder.Services.AddScoped<VeterinarioRepository>();
builder.Services.AddScoped<VeterinarioService>();

builder.Services.AddScoped<ContratacionRepository>();
builder.Services.AddScoped<ContratacionService>();

builder.Services.AddScoped<TurnoRepository>();
builder.Services.AddScoped<TurnoService>();

builder.Services.AddScoped<ConsultaRepository>();
builder.Services.AddScoped<ConsultaService>();

builder.Services.AddScoped<TipoConsultaRepository>();
builder.Services.AddScoped<TipoConsultaService>();

builder.Services.AddScoped<VacunaRepository>();
builder.Services.AddScoped<VacunaService>();

builder.Services.AddScoped<VacunacionRepository>();
builder.Services.AddScoped<VacunacionService>();

builder.Services.AddScoped<CategoriaProductoRepository>();
builder.Services.AddScoped<CategoriaProductoService>();

builder.Services.AddScoped<ProveedorRepository>();
builder.Services.AddScoped<ProveedorService>();

builder.Services.AddScoped<ProductoRepository>();
builder.Services.AddScoped<ProductoService>();

builder.Services.AddScoped<CarritoRepository>();
builder.Services.AddScoped<CarritoService>();

builder.Services.AddScoped<DetalleCarritoRepository>();
builder.Services.AddScoped<DetalleCarritoService>();

builder.Services.AddScoped<FavoritoRepository>();
builder.Services.AddScoped<FavoritoService>();

builder.Services.AddScoped<CompraRepository>();
builder.Services.AddScoped<CompraService>();

builder.Services.AddScoped<DetalleCompraRepository>();
builder.Services.AddScoped<DetalleCompraService>();

builder.Services.AddScoped<VentaRepository>();
builder.Services.AddScoped<VentaService>();

builder.Services.AddScoped<DetalleVentaRepository>();
builder.Services.AddScoped<DetalleVentaService>();

builder.Services.AddScoped<ServicioRepository>();
builder.Services.AddScoped<ServicioService>();

builder.Services.AddScoped<ServicioMascotaRepository>();
builder.Services.AddScoped<ServicioMascotaService>();

builder.Services.AddScoped<ResenaRepository>();
builder.Services.AddScoped<ResenaService>();

builder.Services.AddScoped<RecetaRepository>();
builder.Services.AddScoped<RecetaService>();

builder.Services.AddScoped<DetalleRecetaRepository>();
builder.Services.AddScoped<DetalleRecetaService>();

builder.Services.AddScoped<GastoRepository>();
builder.Services.AddScoped<GastoService>();

builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<UsuarioService>();

builder.Services.AddHttpClient<UploadthingService>();

// Mercado Pago
builder.Services.AddHttpClient<MercadoPagoService>();
builder.Services.AddScoped<PagoRepository>();
builder.Services.AddScoped<PagoService>();

// Portal de salud del cliente

builder.Services.AddScoped<ClienteSaludRepository>();
builder.Services.AddScoped<ClienteSaludService>();

// Empleados
builder.Services.AddScoped<EmpleadoRepository>();
builder.Services.AddScoped<EmpleadoService>();

// Cargos - NUEVO
builder.Services.AddScoped<CargoRepository>();
builder.Services.AddScoped<CargoService>();

// Veterinarios
builder.Services.AddScoped<VeterinarioRepository>();
builder.Services.AddScoped<VeterinarioService>();





// --- CONSTRUCCIÓN DE LA APLICACIÓN ---
var app = builder.Build();

// 5. Configuración del pipeline HTTP (Middlewares)
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();