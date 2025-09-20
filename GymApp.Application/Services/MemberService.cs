using AutoMapper;
using GymApp.Application.Interface;
using GymApp.Core.DTO.MemberDTO;
using GymApp.Core.DTO.PaymentDTO;
using GymApp.Core.DTO.WorkOutPlanDTO;
using GymApp.Core.Entities;

using GymApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace GymApp.Application.Services
{
    public class MemberService : IMemberManege
    {
        private readonly AppDbContext _appDbContext;
        private readonly IMapper _mapper;
        public MemberService(AppDbContext appDbContext, IMapper mapper)
        {
            _appDbContext = appDbContext;
            _mapper = mapper;
        }

        public async Task<List<MemberReqDto>> GetAllMember()
        {

            var Members = await _appDbContext.Members.ToListAsync();
            var Mbrs = _mapper.Map<List<MemberReqDto>>(Members);
            return Mbrs;
        }

        public async Task<MembersDto> GetMemberById(int id)
        {
            var BYId = await _appDbContext.Members.FirstOrDefaultAsync(M => M.MemberId == id);
            var Mebr = _mapper.Map<MembersDto>(BYId);
            return Mebr;
        }


        public async Task<MembersDto?> AddMembers(MemberReqDto memberDto)
        {
            // 1. Validate plan exists
            var plan = await _appDbContext.workoutplans
                .FirstOrDefaultAsync(p => p.PlanId == memberDto.PlanId);

            if (plan == null)
                return null; // Plan not found

            // 2. Map DTO -> Entity
            var memberEntity = _mapper.Map<Member>(memberDto);
            memberEntity.PlanId = plan.PlanId;
            memberEntity.WorkoutPlans = new List<WorkoutPlan> { plan };

            // 3. Save to DB
            await _appDbContext.Members.AddAsync(memberEntity);
            await _appDbContext.SaveChangesAsync();

            // 4. Reload member with related WorkoutPlans
            var savedMember = await _appDbContext.Members
                .Include(m => m.WorkoutPlans)
                .FirstOrDefaultAsync(m => m.MemberId == memberEntity.MemberId);

            // 5. Map to DTO
            var response = _mapper.Map<MembersDto>(savedMember);
            return response;
        }



        public async Task<MembersDto?> Modify(MembersDto membersDto, int id)
        {
            var find = await _appDbContext.Members.FirstOrDefaultAsync(m => m.MemberId == id);
            if (find == null) return null;

            // Update scalar properties only
            find.PlanId = membersDto.PlanId;
            find.Name = membersDto.Name;
            find.Email = membersDto.Email;
            find.Age = membersDto.Age;
            find.Gender = membersDto.Gender;
            find.Contact = membersDto.Contact;
            

            // optional: validate that PlanId exists
            var planExists = await _appDbContext.workoutplans.AnyAsync(p => p.PlanId == membersDto.PlanId);
            if (!planExists)
                throw new Exception($"PlanId {membersDto.PlanId} not found");

            await _appDbContext.SaveChangesAsync();

            return _mapper.Map<MembersDto>(find);

        }

        public async Task<string> Delete(int id)
        {
            var member = await _appDbContext.Members.FindAsync(id);

            if (member == null)
                return "Member not found";

            _appDbContext.Members.Remove(member);
            await _appDbContext.SaveChangesAsync();

            return "Deleted";
        }





        public async Task<List<MembersDto>> GetMemberAllDetails()
        {
            return await _appDbContext.Members
                .Include(m => m.WorkoutPlans)
                .Include(m => m.Payments)
                .Select(m => new MembersDto
                {
                    MemberId=m.MemberId,
                    Name = m.Name,
                    Age = m.Age,
                    Gender = m.Gender,
                    Contact = m.Contact,
                    Email=m.Email,
                    PlanId=m.PlanId,

                    WorkoutPlans = m.WorkoutPlans.Select(wp => new WorkOutPlanDto
                    {
                        
                        PlanName = wp.PlanName,
                        Description = wp.Description,
                        PlaneDetails = wp.PlaneDetails,
                        DurationInDays = wp.DurationInDays,


                    }).ToList(),

                    Payments = m.Payments.Select(p => new PaymentResponseDto
                    {
                        Amount = p.Amount,
                        Date = p.Date,
                        MemberId = p.MemberId,

                    }).ToList()
                })
                .ToListAsync();
        }

    }
}
