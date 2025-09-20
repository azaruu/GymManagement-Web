    using GymApp.Application.Interface;
    using GymApp.Core.DTO.AttendenceDto;
    using GymApp.Core.DTO.AttendenceDTO;
    using GymApp.Infrastructure.Data;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    namespace GymApp.API.Controller
    {
        [Route("api/[controller]")]
        [ApiController]
        public class AttendaceController : ControllerBase
        {
            private readonly IAttendance _attendanceService;
            private readonly AppDbContext _appDbContext;
            public AttendaceController(IAttendance attendanceService, AppDbContext appDbContext)
            {
                _attendanceService = attendanceService;
                _appDbContext = appDbContext;
            }

            // POST: api/attendance
            [HttpPost]
            public async Task<IActionResult> MarkAttendance([FromBody] AttendenceReqDto dto)
            {
                var result = await _attendanceService.MarkAttendance(dto);
            if (result == null)
                return BadRequest("Attendance already exists for this member today.");

            return Ok(result);
            }

            [HttpGet("{memberId}")]
            public async Task<IActionResult> GetAttendance(int memberId, [FromQuery] DateTime? date)
            {
                var data = await _attendanceService.GetAttendance(memberId, date);
                return Ok(data);
            }














            [HttpGet]
            public async Task<ActionResult<IEnumerable<AttendanceResDto>>> GetAllAttendance()
            {
                var data = await _appDbContext.attendences
                    .Include(a => a.member) // to get MemberName
                    .ToListAsync();

                // Map entity -> DTO
                var result = data.Select(a => new AttendanceResDto
                {

                    MemberId = a.MemberId,
                    Name = a.member.Name,
                    DateTime = a.Datetime.Date,
                    Status = a.Status.ToString()
                }).ToList();

                return Ok(result);
            }

        }
    }
