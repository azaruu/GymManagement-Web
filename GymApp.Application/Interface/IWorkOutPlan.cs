using GymApp.Core.DTO.WorkOutPlanDTO;
using GymApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymApp.Application.Interface
{
    public interface IWorkOutPlan
    {
        Task<List<WorkoutPlan>> GetAll();
        Task<WorkoutPlan> WorkoutPlanById(int id);
        Task<WorkOutPlanDto> CreateWorkOutPlan(WorkOutPlanDto workplanDto);
        Task<WorkOutPlanDto>? ModifyPlan(WorkOutPlanDto workoutPlan, int id);
        Task<string> Remove(int id);
    }
}
