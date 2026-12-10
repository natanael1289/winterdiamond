using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using VeterinariaAPI.Data;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Services;



Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddFilter(
    "Microsoft.EntityFrameworkCore.Database.Command",
    LogLevel.Information);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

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

builder.Services.AddHttpClient<MercadoPagoService>();
builder.Services.AddScoped<PagoRepository>();
builder.Services.AddScoped<PagoService>();

// Chatbot con IA (Gemini - Google AI Studio)
builder.Services.AddMemoryCache();
builder.Services.AddScoped<ChatRepository>();
builder.Services.AddHttpClient<ChatService>();
// Límites propios: 8 mensajes/minuto por conversación y tope diario (CHATBOT_LIMITE_DIARIO, por defecto 500)
builder.Services.AddSingleton<ChatLimiteService>();

// Límite global de mensajes al chatbot para no superar la cuota gratuita de Gemini
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("chat", limite =>
    {
        limite.PermitLimit = 30;
        limite.Window = TimeSpan.FromMinutes(1);
        limite.QueueLimit = 0;
    });
});


builder.Services.AddScoped<ClienteSaludRepository>();
builder.Services.AddScoped<ClienteSaludService>();

builder.Services.AddScoped<EmpleadoRepository>();
builder.Services.AddScoped<EmpleadoService>();

builder.Services.AddScoped<CargoRepository>();
builder.Services.AddScoped<CargoService>();

builder.Services.AddScoped<VeterinarioRepository>();
builder.Services.AddScoped<VeterinarioService>();





var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseRateLimiter();

app.MapControllers();

app.Run();