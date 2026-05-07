using first.models.enums;
using first.models.validators;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace first.models.entity
{
    public class Student
    {
        [Required]
        [Key]
        public int Id { get; set; }
        [Required]
        public string ssn { get; set; }
        [Required]
        [MinLength(5)]
        [MaxLength(50)]
        [RegularExpression("^[a-zA-Z ]+$", ErrorMessage = "Name can only contain letters and spaces.")]
        public string name { get; set; }
        [Required]
        [EmailAddress]
        [Unique]
        public string email { get; set; }
        [Required]
        [Range(18,20, ErrorMessage = "Age must be between 18 and 20")]
        public int age { get; set; }
        [Required]
        [DataType(DataType.Date)]
        [DateInPast]
        public DateTime dateOfBirth { get; set; }
        [Required]
        public string address { get; set; }
        public string image { get; set; }
        [Required]
        [EnumDataType(typeof(Level))]
        public Level level { get; set; }

        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }
    }
}
