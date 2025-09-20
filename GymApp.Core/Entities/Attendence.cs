using GymApp.Core.Enum;

using System.ComponentModel.DataAnnotations;


namespace GymApp.Core.Entities
{
    public class Attendence
    {
        [Key]
        public int AttendanceId { get; set; }

        public int MemberId { get; set; }
        public Member? member { get; set; }

        public DateTime Datetime { get; set; } = DateTime.MinValue;

        public AttendenceStatus Status { get; set; }
    }
}
