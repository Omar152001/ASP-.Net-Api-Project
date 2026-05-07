using first.models.context;
using first.models.entity;
using System.ComponentModel.DataAnnotations;

namespace first.models.validators
{
    public class UniqueName : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var depid = ((Department)validationContext.ObjectInstance).Id;
            var context = validationContext.GetService<SchoolContext>();
            var existingDepartment = context.Departments.FirstOrDefault(d => d.Name == (string)value && d.Id != depid);
            if (existingDepartment != null)
            {
                return new ValidationResult("A department with this name already exists.");
            }
            return ValidationResult.Success;
        }
    }
}
