using System.Security.Claims;

namespace VeterinariaWeb.Components.Layout;

/// <summary>
/// Define qué módulos del panel administrativo se muestran en el menú según el rol.
/// Solo controla la navegación visible: los permisos de cada página y de la API no cambian.
/// </summary>
public static class AdminModuleAccess
{
    private static readonly HashSet<string> RutasVeterinario = new(StringComparer.OrdinalIgnoreCase)
    {
        "/admin/mascotas",
        "/admin/turnos",
        "/admin/consultas",
        "/admin/recetas",
        "/admin/vacunas",
        "/admin/vacunaciones",
        "/admin/servicios-mascotas"
    };

    private static readonly HashSet<string> RutasRecepcionista = new(StringComparer.OrdinalIgnoreCase)
    {
        "/admin/clientes",
        "/admin/mascotas",
        "/admin/turnos",
        "/admin/tipos-consulta",
        "/admin/servicios",
        "/admin/servicios-mascotas",
        "/admin/productos",
        "/admin/inventario",
        "/admin/categorias-productos",
        "/admin/proveedores",
        "/admin/ventas",
        "/admin/compras",
        "/admin/gastos"
    };

    /// <summary>
    /// Indica si el usuario puede ver la ruta indicada en el menú administrativo.
    /// </summary>
    public static bool PuedeVer(ClaimsPrincipal usuario, string ruta)
    {
        if (usuario.IsInRole("Administrador"))
            return true;

        if (usuario.IsInRole("Veterinario"))
            return RutasVeterinario.Contains(ruta);

        // Recepcionista y Empleado comparten la vista de recepción y gestión.
        return RutasRecepcionista.Contains(ruta);
    }
}
