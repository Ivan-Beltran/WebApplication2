using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using PaypalServerSdk.Standard;
using PaypalServerSdk.Standard.Authentication;
using PaypalServerSdk.Standard.Controllers;
using PaypalServerSdk.Standard.Models;
using WebApplication2.Data;

using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;

namespace WebApplication2.Controllers
{
    [ApiController]
    public class CheckoutController : Controller
    {
        private readonly AppDbContext _context;
        private readonly OrdersController _ordersController;
        private IConfiguration _configuration;

        public CheckoutController(AppDbContext context,IConfiguration config)
        {
            _context = context;
            _configuration = config;

            // 🔥 Configuración PayPal
            var clientId = _configuration["PayPal:ClientId"];
            var clientSecret = _configuration["PayPal:Secret"];
            

            var client = new PaypalServerSdkClient.Builder()
                .Environment(PaypalServerSdk.Standard.Environment.Sandbox)
                .ClientCredentialsAuth(
                    new ClientCredentialsAuthModel.Builder(clientId, clientSecret).Build()
                )
                .Build();

            _ordersController = client.OrdersController;
        }

        // 🔵 CREAR ORDEN
        [HttpPost("api/orders")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest data)
        {
            try
            {
                var juego = _context.VideoJuegos.FirstOrDefault(x => x.Id == data.GameId);

                if (juego == null)
                    return BadRequest(new { error = "Juego no encontrado" });

                var precio = juego.Precio.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

                var createOrderInput = new CreateOrderInput
                {
                    Body = new OrderRequest
                    {
                        Intent = CheckoutPaymentIntent.Capture,
                        PurchaseUnits = new List<PurchaseUnitRequest>
                {
                    new PurchaseUnitRequest
                    {
                        Amount = new AmountWithBreakdown
                        {
                            CurrencyCode = "USD",
                            MValue = precio
                        },
                        Description = juego.Titulo
                    }
                }
                    }
                };

                var result = await _ordersController.CreateOrderAsync(createOrderInput);
                return StatusCode((int)result.StatusCode, result.Data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message }); // ← ahora devuelve JSON, no HTML
            }
        }

        [HttpPost("api/orders/{orderId}/capture")]
        public async Task<IActionResult> CaptureOrder(string orderId, [FromBody] CaptureOrderRequest data)
        {
            try
            {
                // ✅ Verificar sesión ANTES de procesar
                var usuarioId = HttpContext.Session.GetInt32("usuarioId");
                if (usuarioId == null)
                    return Unauthorized(new { error = "no_session" }); // ← código especial para el JS

                var captureInput = new CaptureOrderInput { Id = orderId };
                var result = await _ordersController.CaptureOrderAsync(captureInput);

                if ((int)result.StatusCode != 201)
                    return StatusCode((int)result.StatusCode, result.Data);

                var juego = _context.VideoJuegos.FirstOrDefault(x => x.Id == data.GameId);
                if (juego == null) return BadRequest(new { error = "Juego no encontrado" });

                string transaccionId = result.Data.PurchaseUnits[0].Payments.Captures[0].Id;

                var compra = new Compra
                {
                    FechaCompra = DateTime.Now,
                    UsuarioId = usuarioId.Value
                };
                _context.Compras.Add(compra);
                await _context.SaveChangesAsync();

                var detalle = new DetalleCompra
                {
                    VideoJuegosId = juego.Id,
                    Cantidad = 1,
                    Total = juego.Precio,
                    EstadoCompra = "Completado",
                    FechaHoraTransaccion = DateTime.Now,
                    CodigoTransaccion = transaccionId,
                    Compra = compra
                };
                _context.DetalleCompra.Add(detalle);
                await _context.SaveChangesAsync();

                return StatusCode((int)result.StatusCode, result.Data);
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.Message ?? "sin inner exception";
                return StatusCode(500, new { error = ex.Message, inner = inner });
            }
        }

    }
}