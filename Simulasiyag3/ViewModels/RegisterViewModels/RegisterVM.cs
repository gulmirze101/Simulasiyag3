using System.ComponentModel.DataAnnotations;

namespace Simulasiyag3.ViewModels.RegisterViewModels
{
    public class RegisterVM
    {
        [Required, MaxLength(256), MinLength(1)]
        public string UserName { get; set; } = string.Empty;

        [Required, MaxLength(256), MinLength(3)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(256), EmailAddress]

        public string EmailAddress { get; set; } = string.Empty;

        [Required, MaxLength(32), MinLength(8), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required, MaxLength(32), MinLength(8), DataType(DataType.Password), Compare(nameof(Password))]

        public string ConfirmPassword { get; set; } = string.Empty;   

    }
}
