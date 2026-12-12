using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using VeterinariaAPI.DTOs.Pago;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class MercadoPagoService : IMercadoPagoService
    {
        private const string BaseUrl = "https://api.mercadopago.com";

        private readonly HttpClient _http;
        private readonly ILogger<MercadoPagoService> _logger;
        private readonly string? _accessToken;
        private readonly string _webhookSecret;
        private readonly string _webBaseUrl;

        public MercadoPagoService(
            HttpClient http,
            IConfiguration config,
            ILogger<MercadoPagoService> logger)
        {
            _http = http;
            _logger = logger;

            _accessToken = config["MercadoPago:AccessToken"];
            _webhookSecret = config["MercadoPago:WebhookSecret"] ?? string.Empty;
            _webBaseUrl = (config["MercadoPago:WebBaseUrl"]
                ?? "https://localhost:7279").TrimEnd('/');

            Moneda = string.IsNullOrWhiteSpace(config["MercadoPago:Moneda"])
                ? "UYU"
                : config["MercadoPago:Moneda"]!;
        }

        public string Moneda { get; }

        public async Task<MercadoPagoOrdenCreada> CrearOrdenAsync(
            string referencia,
            string idempotencyKey,
            decimal monto,
            IEnumerable<PagoItemSnapshotDTO> items,
            string? email)
        {
            EnsureConfigured();

            var orden = new Dictionary<string, object?>
            {
                ["type"] = "online",
                ["processing_mode"] = "manual",
                ["total_amount"] = monto.ToString(
                    "0.00", CultureInfo.InvariantCulture),
                ["external_reference"] = referencia,
                ["items"] = items.Select(i => new Dictionary<string, object?>
                {
                    ["external_code"] = i.IdProducto.ToString(
                        CultureInfo.InvariantCulture),
                    ["title"] = i.Nombre,
                    ["description"] = i.Nombre,
                    ["quantity"] = i.Cantidad,
                    ["unit_price"] = i.PrecioUnitario.ToString(
                        "0.00", CultureInfo.InvariantCulture)
                }).ToList(),
                ["config"] = new Dictionary<string, object?>
                {
                    ["online"] = new Dictionary<string, object?>
                    {
                        ["success_url"] = CrearUrlRetorno(referencia, "success"),
                        ["failure_url"] = CrearUrlRetorno(referencia, "failure"),
                        ["pending_url"] = CrearUrlRetorno(referencia, "pending"),
                        ["auto_return"] = "all"
                    }
                }
            };

            if (!string.IsNullOrWhiteSpace(email))
            {
                orden["payer"] = new Dictionary<string, object?>
                {
                    ["email"] = email.Trim()
                };
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{BaseUrl}/v1/orders");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            request.Headers.Add("X-Idempotency-Key", idempotencyKey);

            request.Content = JsonContent.Create(orden);

            using var response = await _http.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new MercadoPagoException(
                    $"Mercado Pago rechazó la creación de la orden: {body}");
            }

            using var json = JsonDocument.Parse(body);
            var root = json.RootElement;

            var orderId = root.TryGetProperty("id", out var idElement)
                ? idElement.GetString()
                : null;

            var checkoutUrl = root.TryGetProperty("checkout_url", out var urlElement)
                ? urlElement.GetString()
                : null;

            if (string.IsNullOrWhiteSpace(orderId)
                || string.IsNullOrWhiteSpace(checkoutUrl))
            {
                throw new MercadoPagoException(
                    "Mercado Pago no devolvió la orden o la URL de checkout.");
            }

            var status = root.TryGetProperty("status", out var statusElement)
                ? statusElement.GetString()
                : null;

            return new MercadoPagoOrdenCreada
            {
                OrderId = orderId,
                CheckoutUrl = checkoutUrl,
                Estado = status
            };
        }

        public async Task<MercadoPagoOrdenEstado> ConsultarOrdenAsync(
            string orderId)
        {
            EnsureConfigured();

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{BaseUrl}/v1/orders/{Uri.EscapeDataString(orderId)}");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            using var response = await _http.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new MercadoPagoException(
                    $"No se pudo consultar la orden en Mercado Pago: {body}");
            }

            using var json = JsonDocument.Parse(body);
            var root = json.RootElement;

            return new MercadoPagoOrdenEstado
            {
                OrderId = root.TryGetProperty("id", out var id)
                    ? id.GetString() ?? orderId
                    : orderId,
                Status = LeerString(root, "status"),
                StatusDetail = LeerString(root, "status_detail"),
                ExternalReference = LeerString(root, "external_reference"),
                Monto = LeerString(root, "total_amount"),
                Moneda = LeerString(root, "currency")
                    ?? LeerString(root, "currency_id")
            };
        }

        public bool ValidarFirmaWebhook(
            string? xSignature,
            string? xRequestId,
            string? dataId)
        {
            if (string.IsNullOrWhiteSpace(_webhookSecret))
            {
                _logger.LogWarning(
                    "MercadoPago:WebhookSecret no está configurado. " +
                    "Se omite la validación de la firma del webhook.");

                return true;
            }

            if (string.IsNullOrWhiteSpace(xSignature))
                return false;

            string? ts = null;
            string? hash = null;

            foreach (var part in xSignature.Split(','))
            {
                var index = part.IndexOf('=');

                if (index < 0)
                    continue;

                var key = part[..index].Trim();
                var value = part[(index + 1)..].Trim();

                if (key == "ts") ts = value;
                if (key == "v1") hash = value;
            }

            if (string.IsNullOrWhiteSpace(ts)
                || string.IsNullOrWhiteSpace(hash))
            {
                return false;
            }

            var partes = new List<string>();

            if (!string.IsNullOrWhiteSpace(dataId))
                partes.Add($"id:{dataId.ToLowerInvariant()}");

            if (!string.IsNullOrWhiteSpace(xRequestId))
                partes.Add($"request-id:{xRequestId}");

            partes.Add($"ts:{ts}");

            var manifest = string.Join(";", partes) + ";";

            using var hmac = new HMACSHA256(
                Encoding.UTF8.GetBytes(_webhookSecret));

            var computed = Convert.ToHexString(
                hmac.ComputeHash(Encoding.UTF8.GetBytes(manifest)))
                .ToLowerInvariant();

            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(computed),
                Encoding.UTF8.GetBytes(hash));
        }

        private string CrearUrlRetorno(string referencia, string resultado) =>
            $"{_webBaseUrl}/pago/resultado" +
            $"?ref={Uri.EscapeDataString(referencia)}&resultado={resultado}";

        private void EnsureConfigured()
        {
            if (string.IsNullOrWhiteSpace(_accessToken)
                || _accessToken.StartsWith("TEST-COMPLETAR",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Falta configurar MercadoPago:AccessToken en el .env de la API.");
            }
        }

        private static string? LeerString(JsonElement root, string property)
        {
            return root.TryGetProperty(property, out var element)
                ? element.GetString()
                : null;
        }
    }

    public class MercadoPagoOrdenCreada
    {
        public string OrderId { get; set; } = null!;
        public string CheckoutUrl { get; set; } = null!;
        public string? Estado { get; set; }
    }

    public class MercadoPagoOrdenEstado
    {
        public string OrderId { get; set; } = null!;
        public string? Status { get; set; }
        public string? StatusDetail { get; set; }
        public string? ExternalReference { get; set; }
        public string? Monto { get; set; }
        public string? Moneda { get; set; }
    }

    public class MercadoPagoException : Exception
    {
        public MercadoPagoException(string message) : base(message)
        {
        }
    }
}
