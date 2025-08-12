using System.ComponentModel.DataAnnotations;

namespace ExpenseBudgetTracker.Models.Identity
{
    public class CreateUser : ApplicationUser
    {
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public new string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
