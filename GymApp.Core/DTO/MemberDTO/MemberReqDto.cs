using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymApp.Core.DTO.MemberDTO
{
    public class MemberReqDto
    {
        
        public string? Name { get; set; }
        [StringLength(100, MinimumLength = 5)]
        public string Email { get; set; }
        public int Age { get; set; }
        [Required]
        public string Gender { get; set; }
        [Phone]
        public string? Contact { get; set; }
        public int PlanId { get; set; }
    }
}
