using first.models.entity;
using System.ComponentModel.DataAnnotations;

namespace first.models.validators
{
    public class DateInPast : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime dateTime)
            {
                if (dateTime < DateTime.Today)
                {
                    if (validationContext.ObjectInstance is Student student)
                    {
                        int age = DateTime.Today.Year - dateTime.Year;
                        if (age != student.age)
                        {
                            return new ValidationResult("Date of birth must be equal to age.");
                        }
                    }
                    return ValidationResult.Success;
                }
                else
                {
                    return new ValidationResult("Date of birth must be in the past.");
                }
            }
            else
            {
                return new ValidationResult("Invalid date format.");
            }
        }
    }
}
