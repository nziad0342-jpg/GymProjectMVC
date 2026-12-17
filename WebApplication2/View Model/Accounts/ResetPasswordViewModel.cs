using System.ComponentModel.DataAnnotations;

namespace WebApplication2.View_Model.Accounts
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; } = default!;
        public string Token { get; set; } = default!;
        [Required(ErrorMessage ="New Password is required")]
        [DataType(DataType.Password)]
        [Display(Name ="New Password")]
        public string NewPassword { get; set; } = default!;
        [Required(ErrorMessage = "Confirm Password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm  Password")]
        [Compare(nameof(NewPassword),ErrorMessage ="Confrm Password Do not match")]
        public string ConfirmPassword { get; set; } = default!;
    }
}
