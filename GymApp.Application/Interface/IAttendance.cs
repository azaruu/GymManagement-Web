using GymApp.Core.DTO.AttendenceDto;
using GymApp.Core.DTO.AttendenceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymApp.Application.Interface
{
    public interface IAttendance
    {
        Task<AttendanceResDto?> MarkAttendance(AttendenceReqDto attendenceReq);
        Task<List<AttendanceResDto>> GetAttendance(int memberId, DateTime? date);
    }
}
