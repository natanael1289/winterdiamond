using System.Text.RegularExpressions;

namespace VeterinariaWeb.Validaciones;

/// <summary>
/// Reglas para el documento de identidad del cliente.
/// La cédula uruguaya se valida con su dígito verificador; el resto de los
/// tipos (pasaporte, DNI, otro) se aceptan como texto libre.
/// </summary>
public static class DocumentoValidator
{
    public const string Cedula = "CI";
    public const string Pasaporte = "Pasaporte";
    public const string Dni = "DNI";
    public const string Otro = "Otro";

    public const int LargoMaximo = 40;

    private static readonly int[] Pesos = { 2, 9, 8, 7, 6, 3, 4 };

    private static readonly string[] TiposValidos =
    {
        Cedula, Pasaporte, Dni, Otro
    };

    public static string? Normalizar(string? valor)
        => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

    public static string? NormalizarTipo(string? tipo)
    {
        var valor = Normalizar(tipo);

        if (valor == null)
            return null;

        return TiposValidos.FirstOrDefault(
            t => string.Equals(t, valor, StringComparison.OrdinalIgnoreCase));
    }

    public static IEnumerable<string> Validar(string? tipo, string? documento)
    {
        var tipoNormalizado = NormalizarTipo(tipo);
        var documentoNormalizado = Normalizar(documento);

        // Sin tipo elegido no se valida el formato: permite datos históricos.
        if (Normalizar(tipo) == null)
            yield break;

        if (tipoNormalizado == null)
        {
            yield return "El tipo de documento no es válido.";
            yield break;
        }

        if (!string.Equals(tipoNormalizado, Cedula, StringComparison.Ordinal))
        {
            if (documentoNormalizado != null && documentoNormalizado.Length > LargoMaximo)
                yield return $"El documento no puede superar los {LargoMaximo} caracteres.";

            yield break;
        }

        if (documentoNormalizado == null)
        {
            yield return "Ingresá el número de cédula de identidad.";
            yield break;
        }

        var limpio = documentoNormalizado
     .Replace(".", string.Empty)
     .Replace(" ", string.Empty)
     .Trim();

        if (!Regex.IsMatch(limpio, @"^\d{7}-\d$|^\d{8}$"))
        {
            yield return "Ingresá 7 dígitos y un dígito verificador, con guion opcional.";
        }




    }

    public static bool EsCedulaValida(string documento)
    {
        var limpio = documento.Replace(".", string.Empty)
                              .Replace(" ", string.Empty)
                              .Trim();

        string baseNumero;
        char verificador;

        if (Regex.IsMatch(limpio, @"^\d{7}-\d$"))
        {
            baseNumero = limpio[..7];
            verificador = limpio[8];
        }
        else if (Regex.IsMatch(limpio, @"^\d{8}$"))
        {
            baseNumero = limpio[..7];
            verificador = limpio[7];
        }
        else
        {
            return false;
        }

        var suma = 0;

        for (var i = 0; i < baseNumero.Length; i++)
            suma += (baseNumero[i] - '0') * Pesos[i];

        var esperado = (10 - (suma % 10)) % 10;

        return esperado == verificador - '0';
    }
}
