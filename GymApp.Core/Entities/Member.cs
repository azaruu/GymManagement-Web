using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymApp.Core.Entities
{
    public class Member
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // 👈 ensures auto-increment
        public int MemberId { get; set; }

        [Required]
        public string? Name { get; set; }

        [StringLength(100, MinimumLength = 5)]
        public string? Email { get; set; }

        public int Age { get; set; }

        [Required]
        public string? Gender { get; set; }

        [Phone]
        [MinLength(10)]
        [Required]
        [StringLength(15, MinimumLength = 10, ErrorMessage = "Contact number must be between 10–15 digits")]
        [RegularExpression(@"^\+?[0-9]{10,15}$", ErrorMessage = "Invalid contact number")]
        public string Contact { get; set; }

        public DateTime? StartDate { get; set; } = DateTime.Now;

        public int? PlanId { get; set; }
        public int? TrainerId { get; set; }

        public bool IsBlocked { get; set; } = false;

        public ICollection<WorkoutPlan> WorkoutPlans { get; set; }
        public ICollection<Payment> Payments { get; set; }
    }
}
