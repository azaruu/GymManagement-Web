using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymApp.Core.DTO.WorkOutPlanDTO
{
    public class WorkOutPlanDto
    {
        
        public string PlanName { get; set; }
        public string Description { get; set; }
        public int DurationInDays { get; set; }
        public string PlaneDetails { get; set; }
    }
}
