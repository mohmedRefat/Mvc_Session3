using System.ComponentModel.DataAnnotations;

namespace GymApp.ViewModels.AccountViewModels
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = null!;
    }
}
