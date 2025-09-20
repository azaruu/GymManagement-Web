

namespace GymApp.Core.Entities
{
    public class RegisterModel
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Number { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }
        public string? Role { get; set; }
    }
}
