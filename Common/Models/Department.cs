namespace Common.Models
{
    public class Department
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Location { get; set; }

        // ONE Department → MANY Employees
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
