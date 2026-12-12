using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Comun;

namespace VeterinariaAPI.Repositories;

internal static class Paginacion
{
    public static async Task<PaginaResultadoDTO<T>> PaginarAsync<T>(
        IQueryable<T> query,
        int pagina,
        int tamano)
    {
        var total = await query.CountAsync();

        var items = await query
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .ToListAsync();

        return new PaginaResultadoDTO<T>
        {
            Items = items,
            Total = total,
            Pagina = pagina,
            Tamano = tamano,
            TotalPaginas = (int)Math.Ceiling((double)total / tamano)
        };
    }
}
