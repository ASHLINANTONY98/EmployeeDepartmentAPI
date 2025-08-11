namespace Common.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public required string EmpCode { get; set; }
        public required string EmpName { get; set; }
        public int DepartmentId { get; set; }
        public string? Post { get; set; }
        public decimal Salary { get; set; }

        //fk
        public Department? Department { get; set; }
    }
}
