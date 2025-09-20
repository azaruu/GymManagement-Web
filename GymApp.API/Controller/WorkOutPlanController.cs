using GymApp.API.Responses;
using GymApp.Application.Interface;
using GymApp.Core.DTO.WorkOutPlanDTO;

using Microsoft.AspNetCore.Mvc;

namespace GymApp.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkOutPlanController : ControllerBase
    {
        private readonly IWorkOutPlan  _workoutplan;

        public WorkOutPlanController(IWorkOutPlan workoutplan)
        {
            _workoutplan = workoutplan;
        }

        [HttpGet]
        public async Task<ActionResult<List<WorkOutPlanDto>>> GetAllPLan()
        {
            var Plans = await _workoutplan.GetAll();

            var Response = new ApiResponse<object>
            {
                Data = Plans,
                IsSuccess = true,
                StatusCode = 200,
                StatusMessage = "Ok"

            };
            return Ok(Plans);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> PlanById(int id)
        {
            var PlanBy = await _workoutplan.WorkoutPlanById(id);
            var Response = new ApiResponse<object>
            {
                Data = PlanBy,
                IsSuccess = true,
                StatusCode = 200,
                StatusMessage = "Success",
            };

            return Ok(Response);
        }

        [HttpPost]
        public async Task<ActionResult<WorkOutPlanDto>> CreateWorkOutPlan(WorkOutPlanDto workoutPlan)
        {
            var AddPlan = await _workoutplan.CreateWorkOutPlan(workoutPlan);
            var Response = new ApiResponse<object>
            {
                StatusMessage = "Successly Added",
                StatusCode = 200,
                IsSuccess = true,
                Data = AddPlan

            };
            return Ok(Response);
        }




        [HttpPatch]
        public async Task<ActionResult> ModifyPlans(WorkOutPlanDto workoutPlan, int id)
        {
            var updatedPlan = await _workoutplan.ModifyPlan(workoutPlan, id);

            if (updatedPlan == null)
                return NotFound(new { Message = "Plan not found" });

            return Ok(new { Message = "Plan updated successfully", Data = updatedPlan });
        }


        [HttpDelete]
        public async Task<ActionResult> Remove(int id)
        {
            var Rplan = _workoutplan.Remove(id);
            if (Rplan == null) return null;
            return Ok("Delected");
        }
    }
}
