namespace PaginationExample.Entities
{
    public class Job
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Salary { get; set; }

        // Foreign key
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
