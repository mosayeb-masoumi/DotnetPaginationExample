namespace PaginationExample.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Relation: One user has many jobs
        public ICollection<Job> Jobs { get; set; } = new List<Job>();
    }
}
