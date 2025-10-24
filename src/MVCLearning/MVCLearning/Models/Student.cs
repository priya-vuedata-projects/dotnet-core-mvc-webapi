using System.ComponentModel.DataAnnotations;

namespace MVCLearning.Models
{
    public class Student : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name can only contain letters and spaces.")]
        public string Name { get; set; }

        [Range(18, 60)]
        public int Age { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Display(Name = "Enrollment Date")]
        [FutureDateNotAllowed]
        public DateTime EnrollmentDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.IsNullOrEmpty(Email) && !Email.EndsWith("@example.com", StringComparison.OrdinalIgnoreCase))
            {
                yield return new ValidationResult(
                    "Email must be from domain example.com",
                    new[] { nameof(Email) });
            }
        }
    }

    public class FutureDateNotAllowedAttribute : ValidationAttribute
    {
        public FutureDateNotAllowedAttribute()
        {
            ErrorMessage = "Enrollment date cannot be in the future.";
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateTime date)
            {
                if (date >= DateTime.Now)
                {
                    return new ValidationResult(ErrorMessage);
                }
            }

            return ValidationResult.Success!;
        }
    }
}
