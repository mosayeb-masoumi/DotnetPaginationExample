namespace PaginationExample.Dtos
{
    public class UserCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public List<JobCreateDto> Jobs { get; set; } = new();
    }
}
