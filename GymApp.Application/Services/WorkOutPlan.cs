using AutoMapper;
using GymApp.Application.Interface;
using GymApp.Core.DTO.WorkOutPlanDTO;
using GymApp.Core.Entities;
using GymApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace GymApp.Application.Services
{
    public class WorkOutPlan : IWorkOutPlan
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _dbContext;
        public WorkOutPlan(AppDbContext appDbContext, IMapper mapper)
        {
            _dbContext = appDbContext;
            _mapper = mapper;
        }


        public async Task<List<WorkoutPlan>> GetAll()
        {
            return await _dbContext.workoutplans.ToListAsync();
        }

        public async Task<WorkoutPlan> WorkoutPlanById(int id)
        {
            return await _dbContext.workoutplans.FirstOrDefaultAsync(w => w.PlanId == id);
        }


        public async Task<WorkOutPlanDto> CreateWorkOutPlan(WorkOutPlanDto workplanDto)
        {
            // Map DTO to entity
            var workPlan = _mapper.Map<WorkoutPlan>(workplanDto);

            // Add to database
            await _dbContext.workoutplans.AddAsync(workPlan);
            await _dbContext.SaveChangesAsync();

            // Map the saved entity back to DTO to include database-generated fields
            return _mapper.Map<WorkOutPlanDto>(workPlan);
        }


        public async Task<WorkOutPlanDto>? ModifyPlan(WorkOutPlanDto workoutPlan, int id)
        {
            var plan = await _dbContext.workoutplans.FirstOrDefaultAsync(W => W.PlanId == id);

            if (plan == null) return null;

            _mapper.Map(workoutPlan, plan);

            await _dbContext.SaveChangesAsync(); // ✅ correctly awaited

            return _mapper.Map<WorkOutPlanDto>(plan); // ✅ return updated entity mapped back to DTO
        }


        public async Task<string> Remove(int id)
        {
            var Rplan = await _dbContext.workoutplans.FirstOrDefaultAsync(P => P.PlanId == id);

            if (Rplan == null) return null;
            _dbContext.workoutplans.Remove(Rplan);
            await _dbContext.SaveChangesAsync();
            return "Removed";
        }
    }
}
