using first.models.validators;
using System.ComponentModel.DataAnnotations;

namespace first.models.entity
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [UniqueName]
        public string Name { get; set; }
        [Required]
        public string Location { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string Manager { get; set; }

        public ICollection<Student>? Students { get; set; }
    }
}
