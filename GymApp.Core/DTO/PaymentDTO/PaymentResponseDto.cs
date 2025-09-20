

namespace GymApp.Core.DTO.PaymentDTO
{
    public class PaymentResponseDto
    {
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Paid";
        public DateTime Date { get; set; }
        public int MemberId { get; set; }
    }
}
