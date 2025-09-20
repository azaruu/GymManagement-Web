using GymApp.Core.DTO.PaymentDTO;
using GymApp.Core.DTO.WorkOutPlanDTO;
using System.ComponentModel.DataAnnotations;
namespace GymApp.Core.DTO.MemberDTO
{
    public class  MembersDto
    {
        public int MemberId { get; set; }
        public string? Name { get; set; }
        [Range(12, 60)]
        public int Age { get; set; }
        public string? Email { get; set; }
        [Required]
        public string Gender { get; set; }
        [Phone]
        public string? Contact { get; set; }
        public int? PlanId { get; set; }
        public List<WorkOutPlanDto>? WorkoutPlans { get; set; }
        public List<PaymentResponseDto>? Payments { get; set; }
    }
}
