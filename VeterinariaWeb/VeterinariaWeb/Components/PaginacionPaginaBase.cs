using Microsoft.AspNetCore.Components;

namespace VeterinariaWeb.Components;

public abstract class PaginacionPaginaBase : ComponentBase
{
    public const int RegistrosPorPagina = 10;

    protected int Pagina { get; private set; } = 1;

    protected int TotalPaginas(int total) =>
        Math.Max(1, (int)Math.Ceiling(total / (double)RegistrosPorPagina));

    protected IEnumerable<T> PaginaDe<T>(IEnumerable<T> items)
    {
        var lista = items as ICollection<T> ?? items.ToList();
        var pagina = Math.Clamp(Pagina, 1, TotalPaginas(lista.Count));

        return lista
            .Skip((pagina - 1) * RegistrosPorPagina)
            .Take(RegistrosPorPagina);
    }

    protected void CambiarPagina(int pagina)
    {
        Pagina = Math.Max(1, pagina);
    }
}
