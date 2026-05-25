using System;
using System.ComponentModel.DataAnnotations;

namespace ContactsApp.Models
{
    public class Contact
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя обязательно")]
        [MinLength(2, ErrorMessage = "Имя должно содержать минимум 2 символа")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [RegularExpression(@"^(\+375|80)\d{9}$", ErrorMessage = "Формат: +375XXXXXXXXX или 80XXXXXXXXX")]
        public string MobilePhone { get; set; }

        [MaxLength(100, ErrorMessage = "Должность не длиннее 100 символов")]
        public string JobTitle { get; set; }

        [DataType(DataType.Date)]
        [CustomValidation(typeof(Contact), nameof(ValidateBirthDate))]
        public DateTime? BirthDate { get; set; }

        public static ValidationResult ValidateBirthDate(DateTime? date, ValidationContext context)
        {
            if (date == null) return ValidationResult.Success;
            if (date.Value < new DateTime(1900, 1, 1))
                return new ValidationResult("Дата не может быть раньше 1900 года");
            if (date.Value > DateTime.Today)
                return new ValidationResult("Дата не может быть в будущем");
            return ValidationResult.Success;
        }
    }
}