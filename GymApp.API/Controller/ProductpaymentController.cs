using GymApp.Core.Entities;
using GymApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Stripe.Checkout;


namespace GymApp.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductpaymentController : ControllerBase
    {

        [HttpPost("create-checkout-session")]
        public ActionResult CreateCheckoutSession([FromBody] List<CheckoutItemDto> cartItems)
        {
            var domain = "http://localhost:5173";

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = cartItems.Select(item => new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "usd",
                        UnitAmount = (long)(item.ProductPrice * 100),
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.ProductName,
                        }
                    },
                    Quantity = item.Quantity
                }).ToList(),
                Mode = "payment",
                SuccessUrl = domain + "/success",
                CancelUrl = domain + "/cancel"
            };

            var service = new SessionService();
            var session = service.Create(options);

            return Ok(new { url = session.Url });
        }
    }
}