using System.ComponentModel.DataAnnotations;

namespace Simulasiyag3.ViewModels.LoginViewModels
{
    public class LoginVM
    {

        [Required, MaxLength(256)]
        public string UserName { get; set; } = string.Empty;

        [Required, MaxLength]
        public string EmailAddress  { get; set ;}   = string.Empty;
         public string Password { get; set; }= string.Empty;

        public bool IsRemember { get; set; }

    }
}
