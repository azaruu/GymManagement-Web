    using AutoMapper;
    using GymApp.Infrastructure.Data;
    using GymApp.Core.DTO.AttendenceDto;
    using GymApp.Core.DTO.AttendenceDTO;
    using GymApp.Core.Entities;
    using Microsoft.EntityFrameworkCore;
    using GymApp.Application.Interface;

    namespace GymApp.Application.Services 
    {
        public class AttendanceService : IAttendance
        {
            private readonly IMapper _mapper;
            private readonly AppDbContext _appDbContext;
            public AttendanceService(AppDbContext appDbContext, IMapper mapper)
            {
                _appDbContext = appDbContext;
                _mapper = mapper;
            }

            public async Task<AttendanceResDto?> MarkAttendance(AttendenceReqDto attendenceReq)
            {
                var memberExists = await _appDbContext.Members
            .AnyAsync(m => m.MemberId == attendenceReq.MemberId);

                if (!memberExists)
                {
                    throw new Exception($"Member with ID {attendenceReq.MemberId} does not exist.");
                }


                bool Exist = await _appDbContext.attendences
                    .AnyAsync(a => a.MemberId == attendenceReq.MemberId
                                && a.Datetime.Date == attendenceReq.DateTime.Date);

                if (Exist)
                {
                    return null; // or throw exception / return error response
                }

                var attendance = new Attendence
                {
                    MemberId = attendenceReq.MemberId,
                    Datetime = attendenceReq.DateTime.Date,
                    Status = attendenceReq.attendencestatus
                };

                await _appDbContext.attendences.AddAsync(attendance);
                await _appDbContext.SaveChangesAsync();

                return new AttendanceResDto
                {
                    MemberId = attendance.MemberId,
                    DateTime = attendance.Datetime,
                    Status = attendance.Status.ToString()
                };
            }

            public async Task<List<AttendanceResDto>> GetAttendance(int memberId, DateTime? date)
            {
                var query = _appDbContext.attendences
                    .Include(a => a.member)
                    .Where(a => a.MemberId == memberId);

                if (date.HasValue)
                    query = query.Where(a => a.Datetime == date.Value.Date);

                var data = await query.ToListAsync();

                return _mapper.Map<List<AttendanceResDto>>(data);
            }
        }
    }

