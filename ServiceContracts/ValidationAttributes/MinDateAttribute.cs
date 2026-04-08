namespace ServiceContracts.ValidationAttributes
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class MinDateAttribute : ValidationAttribute
    {
        private readonly DateTime _minDate;

        public MinDateAttribute(string? minDate = "2000-01-01")
        {
            _minDate = DateTime.Parse(minDate!);
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            DateTime date = (DateTime)value;

            if (date < _minDate)
            {
                return new ValidationResult(ErrorMessage ?? $"Date must be after {_minDate.ToShortDateString()}");
            }

            return ValidationResult.Success;
        }
    }
}
