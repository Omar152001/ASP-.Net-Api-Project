using first.models.entity;

namespace first.models.Dtos
{
    public class DepartmentDto
    {
        public string DeptName { get; set; }
        public List<string> StudentNames { get; set; }
        public int stdCount { get; set; }
        public string msg { get; set; }
    }
}
