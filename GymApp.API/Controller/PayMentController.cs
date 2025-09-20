using GymApp.API.Responses;
using GymApp.Application.Interface;
using GymApp.Core.DTO.PaymentDTO;

using Microsoft.AspNetCore.Mvc;

namespace GymApp.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayMentController : ControllerBase
    {
        private readonly IPaymenet _payment;

        public PayMentController(IPaymenet paymenet)
        {
            _payment = paymenet;
        }
        [HttpPost]
        public async Task<ActionResult> AddPayment(PaymentDto paymentDto)
        {
            var pay = await _payment.AddPayment(paymentDto);

            if (pay == null) return null;
            var Response = new ApiResponse<object>
            {
                IsSuccess = true,
                StatusCode = 200,
                Data = pay,
                StatusMessage = "Succeed Payment"
            };
            return Ok(Response);
        }

        [HttpGet("Member/{Id}")]
        public async Task<ActionResult> GetPaymentByMember(int Id)
        {
            var pay = await _payment.GetPaymentByMember(Id);
             if (pay == null) return NotFound("No Payment found"); ;

            var Response = new ApiResponse<object>
            {
                StatusCode = 200,
                StatusMessage = $" Member :{Id}",
                Data = pay,
                IsSuccess = true
            };
            return Ok(Response);
        }
        [HttpGet("Member/{Id}/Total")]
        public async Task<ActionResult> TotalPaymentByMember(int Id)
        {
            var Sum = await _payment.GetTotalPaymentByMember(Id);
            return Ok(new ApiResponse<object>
            {
                IsSuccess = true,
                StatusCode = 200,
                Data = Sum,
                StatusMessage = "Toatal Payment",
            });
        }



        [HttpPost("Pay")]
        public async Task<IActionResult> UserPay(int userId, decimal amount)
        {
            var result = await _payment.UserPaymentProcess(userId, amount);
            return Ok(new ApiResponse<object>
            {
                IsSuccess = true,
                StatusCode = 200,
                Data = result,
                StatusMessage = "Payment processed"
            });
        }
    }
}
