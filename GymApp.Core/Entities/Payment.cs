
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace GymApp.Core.Entities
{
    public class Payment
    {
        [Key] public int PaymentId { get; set; }
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;


        public int MemberId { get; set; }
        public Member member { get; set; }
    }
}
