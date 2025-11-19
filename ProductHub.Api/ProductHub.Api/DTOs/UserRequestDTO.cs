namespace ProductHub.Api.DTOs
{
    public class UserRequestDTO
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
