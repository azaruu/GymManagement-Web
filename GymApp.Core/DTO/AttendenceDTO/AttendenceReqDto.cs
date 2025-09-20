using System.Text.Json.Serialization;
using GymApp.Core.Enum;

namespace GymApp.Core.DTO.AttendenceDTO
{
    public class AttendenceReqDto
    {
        public int MemberId { get; set; }
        public DateTime DateTime { get; set; }

        [JsonPropertyName("status")]
        public AttendenceStatus attendencestatus { get; set; }
    }
}
