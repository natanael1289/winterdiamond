using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace VeterinariaWeb.Services;

public class CheckoutTokenService
{
    private const int MinutosVigencia = 30;

    private readonly IDataProtector _protector;

    public CheckoutTokenService(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector("Tramana.CheckoutDirecto.v1");
    }

    public string Crear(int idProducto, int cantidad)
    {
        var payload = new Payload
        {
            IdProducto = idProducto,
            Cantidad = cantidad,
            Expira = DateTimeOffset.UtcNow
                .AddMinutes(MinutosVigencia)
                .ToUnixTimeSeconds()
        };

        return _protector.Protect(JsonSerializer.Serialize(payload));
    }

    public Payload? Leer(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        try
        {
            var json = _protector.Unprotect(token);
            var payload = JsonSerializer.Deserialize<Payload>(json);

            if (payload == null
                || payload.Expira < DateTimeOffset.UtcNow.ToUnixTimeSeconds())
            {
                return null;
            }

            return payload;
        }
        catch
        {
            return null;
        }
    }

    public class Payload
    {
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public long Expira { get; set; }
    }
}
