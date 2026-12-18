using System.ComponentModel.DataAnnotations;

namespace GymApp.ViewModels.AccountViewModels
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; } = null!;
        public string Token { get; set; } = null!;

        [Required(ErrorMessage = "New password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "New password")]
        public string NewPassword { get; set; } = null!;

        [Required(ErrorMessage = "Confirm the new password")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare(nameof(NewPassword), ErrorMessage = "Passwords don't match")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
