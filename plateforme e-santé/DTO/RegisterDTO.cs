using System.ComponentModel.DataAnnotations;

namespace plateforme_e_santé.DTO
{
    public class RegisterDTO
    {
        public string UserName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string Role { get; set; }

    }
}
