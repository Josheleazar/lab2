using System.ComponentModel.DataAnnotations;
namespace lab1.Models
{
    public class Registration{
        [Required(ErrorMessage = "Name is required")]
        public required string Name {get; set;}

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public required string Password {get; set;}

        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public required string ConfirmPassword {get; set;}

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email address")]
        public required string Email {get; set;}

        [Required(ErrorMessage = "Age is required")]
        [Range(21, 30, ErrorMessage = "Age must be between 21 and 30")]
        public required int Age {get; set;}

    }
}