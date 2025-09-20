
using System.Text.Json.Serialization;

namespace GymApp.Core.DTO.AttendenceDto
{
    #region Requset
    public class AttendanceResDto
    {
        public int MemberId { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Name { get; set; }
        
        public DateTime DateTime { get; set; }
        public string Status { get; set; }
    }
    #endregion

    

}
