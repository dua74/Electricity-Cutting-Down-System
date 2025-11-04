using System.ComponentModel.DataAnnotations;

namespace CuttingPortalMVC.Models
{
    public class LoginViewModel
    {

        [Required]
        [Display(Name = "اسم المستخدم")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "كلمة المرور")]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
