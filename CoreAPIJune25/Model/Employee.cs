namespace CoreAPIJune25.Model
{
    public class Employee
    {
        public int Id { get; set; }
        public string? ename { get; set; }
        public string? eaddr { get; set; }
        public string? esal { get; set; }
    }
    public class EmployeeDTO
    {
        public string? ename { get; set; }
        public string? eaddr { get; set; }
        public string? esal { get; set; }
    }
}
