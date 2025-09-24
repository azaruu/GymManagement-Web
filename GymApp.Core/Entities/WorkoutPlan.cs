
using System.ComponentModel.DataAnnotations;

using System.Text.Json.Serialization;


namespace GymApp.Core.Entities
{
    public class WorkoutPlan
    {
        [Key]
        public int PlanId { get; set; }
        public string? PlanName { get; set; }
        public string? Description { get; set; }
        public int DurationInDays { get; set; }
        public string? PlaneDetails { get; set; }

        public int? MemberId { get; set; }
        [JsonIgnore]
        public Member? Members { get; set; }
    }
}
