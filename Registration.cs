using System.ComponentModel.DataAnnotations;
namespace joshapp.Models
{
    public class Registration
    {
        [Required(ErrorMessage = "Name is required")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public required string Password { get; set; }

        [Compare("Password", ErrorMessage = "Passwords and comfirmation do not match.")]
        [DataType(DataType.Password)]
        public required string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Age is required")]
        [Range(21,30, ErrorMessage = "Age must be between 21 and 30")]
        public required int Age { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\d)[A-Za-z\d]{7,20}$", ErrorMessage = "User ID must contain at least one uppercase letter, one digit, and must be between 7 and 20 charaters")]
        public required string UserID { get; set; }
    }

}
