namespace PaginationExample.Dtos
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Include jobs for display
        public List<JobDto> Jobs { get; set; } = new();
    }
}
