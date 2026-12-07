using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using VeterinariaWeb.Components;
using VeterinariaWeb.Models.Usuario;
using VeterinariaWeb.Services;

var builder = WebApplication.CreateBuilder(args);

// AUTENTICACION
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/acceso-denegado";
        options.Cookie.Name = "Tramana.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorization();

// BLAZOR
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

// SERVICIOS
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<SesionService>();
builder.Services.AddScoped<EmpleadoService>();
builder.Services.AddScoped<EmpleadoService>();
builder.Services.AddScoped<CargoService>(); // NUEVO
builder.Services.AddScoped<CuentaEmpleadoService>();
builder.Services.AddScoped<VeterinarioService>();

builder.Services.AddScoped<CuentaEmpleadoService>();
builder.Services.AddScoped<VeterinarioService>();
builder.Services.AddScoped<UsuarioAdminService>();
builder.Services.AddScoped<MascotaService>();
builder.Services.AddScoped<TurnoService>();
builder.Services.AddScoped<ServicioService>();
builder.Services.AddScoped<TipoConsultaService>();
builder.Services.AddScoped<ConsultaService>();
builder.Services.AddScoped<ContratacionService>();
builder.Services.AddScoped<ServicioMascotaService>();
builder.Services.AddScoped<CategoriaProductoService>();
builder.Services.AddScoped<ProveedorService>();
builder.Services.AddScoped<ProductoService>();
builder.Services.AddScoped<CompraService>();
builder.Services.AddScoped<DetalleCompraService>();
builder.Services.AddScoped<GastoService>();
builder.Services.AddScoped<VacunaService>();
builder.Services.AddScoped<VacunacionService>();
builder.Services.AddScoped<RecetaService>();
builder.Services.AddScoped<DetalleRecetaService>();
builder.Services.AddScoped<CarritoService>();
builder.Services.AddScoped<VentaService>();
builder.Services.AddScoped<DetalleVentaService>();
builder.Services.AddScoped<FavoritoService>();
builder.Services.AddScoped<ResenaService>();
builder.Services.AddScoped<AuthenticatedApiClient>();

// CONEXION CON LA API
var baseUrl = builder.Configuration["ApiSettings:BaseUrl"];

if (string.IsNullOrWhiteSpace(baseUrl))
{
    throw new InvalidOperationException(
        "Falta configurar ApiSettings:BaseUrl en appsettings.json."
    );
}

builder.Services.AddHttpClient("AuthenticatedAPI", client =>
{
    client.BaseAddress = new Uri(baseUrl);
});

builder.Services.AddHttpClient("VeterinariaAPI", client =>
{
    client.BaseAddress = new Uri(baseUrl);
});

builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>()
      .CreateClient("AuthenticatedAPI"));

var app = builder.Build();

// CONFIGURACION GENERAL
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found");

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// ==========================================
// INICIAR SESION
// ==========================================

app.MapPost("/auth/login", async (
    HttpContext context,
    IHttpClientFactory factory) =>
{
    var dto = await context.Request.ReadFromJsonAsync<LoginDTO>();

    if (dto == null ||
        string.IsNullOrWhiteSpace(dto.NombreUsuario) ||
        string.IsNullOrWhiteSpace(dto.Password))
    {
        return Results.BadRequest(new
        {
            mensaje = "Ingresá el usuario y la contraseña."
        });
    }

    var http = factory.CreateClient("VeterinariaAPI");

    var credenciales = new
    {
        NombreUsuario = dto.NombreUsuario.Trim(),
        PasswordHash = dto.Password
    };

    using var respuesta = await http.PostAsJsonAsync(
        "api/Usuario/Login",
        credenciales
    );

    if (!respuesta.IsSuccessStatusCode)
    {
        return Results.Json(
            new { mensaje = "Usuario o contraseña incorrectos." },
            statusCode: 401
        );
    }

    var usuario = await respuesta.Content
        .ReadFromJsonAsync<LoginResponseDTO>();

    if (usuario == null || string.IsNullOrWhiteSpace(usuario.Token))
    {
        return Results.Unauthorized();
    }

    await CrearSesion(context, usuario);

    return Results.Ok(new
    {
        mensaje = "Sesión iniciada correctamente.",
        rol = usuario.Rol,
        nombreUsuario = usuario.NombreUsuario,
        idCliente = usuario.IdCliente,
        idEmpleado = usuario.IdEmpleado
    });


    //return Results.Ok(new
    //{
    //    mensaje = "Sesión iniciada correctamente.",
    //    rol = usuario.Rol
    //});

});

// ==========================================
// REGISTRAR CUENTA E INICIAR SESION
// ==========================================

app.MapPost("/auth/registro", async (
    HttpContext context,
    IHttpClientFactory factory) =>
{
    var dto = await context.Request.ReadFromJsonAsync<LoginDTO>();

    if (dto == null ||
        string.IsNullOrWhiteSpace(dto.NombreUsuario) ||
        string.IsNullOrWhiteSpace(dto.Password))
    {
        return Results.BadRequest(new
        {
            mensaje = "Ingresá un usuario y una contraseña."
        });
    }

    var http = factory.CreateClient("VeterinariaAPI");
    var nombreUsuario = dto.NombreUsuario.Trim();

    // 1. Crear la cuenta
    var nuevoUsuario = new
    {
        NombreUsuario = nombreUsuario,
        PasswordHash = dto.Password,
        Rol = "Cliente",
        IdCliente = (int?)null,
        IdEmpleado = (int?)null
    };

    using var registro = await http.PostAsJsonAsync(
        "api/Usuario/registro",
        nuevoUsuario
    );

    if (!registro.IsSuccessStatusCode)
    {
        var error = await registro.Content.ReadAsStringAsync();

        return Results.Json(
            new
            {
                mensaje = string.IsNullOrWhiteSpace(error)
                    ? "No se pudo crear la cuenta."
                    : error
            },
            statusCode: (int)registro.StatusCode
        );
    }

    // 2. Iniciar sesión con la cuenta recién creada
    var credenciales = new
    {
        NombreUsuario = nombreUsuario,
        PasswordHash = dto.Password
    };

    using var respuesta = await http.PostAsJsonAsync(
        "api/Usuario/Login",
        credenciales
    );

    if (!respuesta.IsSuccessStatusCode)
    {
        return Results.Json(
            new
            {
                mensaje = "La cuenta se creó, pero no se pudo iniciar sesión automáticamente."
            },
            statusCode: 401
        );
    }

    var usuario = await respuesta.Content
        .ReadFromJsonAsync<LoginResponseDTO>();

    if (usuario == null || string.IsNullOrWhiteSpace(usuario.Token))
    {
        return Results.Problem(
            "La API no devolvió un token válido."
        );
    }

    // 3. Crear la sesión
    await CrearSesion(context, usuario);

    return Results.Ok(new
    {
        mensaje = "Cuenta creada e iniciada sesión correctamente.",
        rol = usuario.Rol
    });
});

// ==========================================
// CERRAR SESION
// ==========================================

app.MapPost("/auth/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme
    );

    return Results.Ok();
});

app.MapGet("/auth/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme
    );

    return Results.Redirect("/");
});

// COMPONENTES
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

// ==========================================
// METODO PARA CREAR LA SESION
// ==========================================

static async Task CrearSesion(
    HttpContext context,
    LoginResponseDTO usuario)
{
    var claims = new List<Claim>
    {
        new Claim(
            ClaimTypes.NameIdentifier,
            usuario.IdUsuario.ToString()
        ),
        new Claim(
            ClaimTypes.Name,
            usuario.NombreUsuario
        ),
        new Claim(
            ClaimTypes.Role,
            usuario.Rol
        ),
        new Claim(
            "access_token",
            usuario.Token
        )
    };

    if (usuario.IdCliente.HasValue)
    {
        claims.Add(new Claim(
            "IdCliente",
            usuario.IdCliente.Value.ToString()
        ));
    }

    if (usuario.IdEmpleado.HasValue)
    {
        claims.Add(new Claim(
            "IdEmpleado",
            usuario.IdEmpleado.Value.ToString()
        ));
    }

    var identidad = new ClaimsIdentity(
        claims,
        CookieAuthenticationDefaults.AuthenticationScheme
    );

    var principal = new ClaimsPrincipal(identidad);

    await context.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        principal,
        new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = new DateTimeOffset(
                usuario.Expira.ToUniversalTime()
            ),
            AllowRefresh = true
        }
    );
}
