using GymApp.Core.Enum;
using GymApp.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApp.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashBoardController : ControllerBase
    {
        private readonly AppDbContext _db;
        public DashBoardController(AppDbContext appDbContext)
        {
            _db = appDbContext;
        }


        [HttpGet("dashboard/summary")]
        public async Task<IActionResult> GetDashboardSummary()
        {
            var totalMembers = await _db.Members.CountAsync();
            var totalRevenue = await _db.payments.SumAsync(p => p.Amount);
            var todayAttendance = await _db.attendences
                .CountAsync(a => a.Datetime.Date == DateTime.Today && a.Status == AttendenceStatus.Present);

            return Ok(new
            {
                TotalMembers = totalMembers,
                TotalRevenue = totalRevenue,
                TodayAttendance = todayAttendance
            });
        }



        [HttpGet("dashboard/monthly-revenue")]
        public async Task<IActionResult> GetMonthlyRevenue()
        {
            var monthlyRevenue = await _db.payments
                .Where(p => p.Date.Year == DateTime.Now.Year)
                .GroupBy(p => p.Date.Month)
                .Select(g => new { Month = g.Key, Revenue = g.Sum(p => p.Amount) })
                .ToListAsync();

            return Ok(monthlyRevenue);
        }
    }
}
