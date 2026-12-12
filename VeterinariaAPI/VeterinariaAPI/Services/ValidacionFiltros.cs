namespace VeterinariaAPI.Services;

internal static class ValidacionFiltros
{
    public static void Validar(int pagina, int tamano)
    {
        if (pagina < 1)
        {
            throw new ArgumentException(
                "La página debe ser mayor o igual a 1.");
        }

        if (tamano < 1 || tamano > 50)
        {
            throw new ArgumentException(
                "El tamaño debe estar entre 1 y 50.");
        }
    }
}
