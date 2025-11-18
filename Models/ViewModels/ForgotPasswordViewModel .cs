using System.ComponentModel.DataAnnotations;

namespace IdentityManager_RA.Models.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }


    }
}

