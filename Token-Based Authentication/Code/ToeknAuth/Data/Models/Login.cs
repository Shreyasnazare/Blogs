using System.ComponentModel.DataAnnotations;

namespace TokenAuth.Data.Models
{
    public class Login
    {


        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
