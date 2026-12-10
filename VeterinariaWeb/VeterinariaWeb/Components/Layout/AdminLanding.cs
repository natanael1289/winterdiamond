using System.Security.Claims;

namespace VeterinariaWeb.Components.Layout;

public static class AdminLanding
{
    public const string Administrador = "/admin/dashboard";
    public const string Recepcionista = "/admin/clientes";
    public const string Veterinario = "/admin/consultas";

    public static string ParaRol(string? rol) => rol switch
    {
        "Administrador" => Administrador,
        "Veterinario" => Veterinario,
        "Recepcionista" or "Empleado" => Recepcionista,
        _ => "/"
    };

    public static string Para(ClaimsPrincipal usuario)
    {
        if (usuario.IsInRole("Administrador"))
            return Administrador;

        if (usuario.IsInRole("Veterinario"))
            return Veterinario;

        if (usuario.IsInRole("Recepcionista") || usuario.IsInRole("Empleado"))
            return Recepcionista;

        return "/";
    }
}
