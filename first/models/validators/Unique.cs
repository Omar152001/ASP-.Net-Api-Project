using first.models.context;
using first.models.entity;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;

namespace first.models.validators
{
    public class Unique : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var schoolContext = validationContext.GetService<SchoolContext>();
            var student = validationContext.ObjectInstance as Student;
            var myssn = student.ssn;
            if (schoolContext == null)
            {
                return new ValidationResult("Database context is not available");
            }

            if (value == null)
            {
                return new ValidationResult("Email is required");
            }
            else
            {
                if (value is string)
                {
                    string suppliedValue = (string)value;
                    var emailexists = schoolContext.Students.Where(s => s.ssn != myssn ).Any(s => s.email == suppliedValue);

                    if (emailexists)
                    {
                        return new ValidationResult("Email already exists");
                    }
                }
                else
                {
                    return new ValidationResult("Invalid email format");

                }

                return ValidationResult.Success;
            }
        }
    }
}
