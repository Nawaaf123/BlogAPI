namespace BlogAPI.Models
{
    public class UserCreateRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string? Email { get; set; }
    }
}
