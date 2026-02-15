using System.ComponentModel.DataAnnotations;

namespace TokenAuth.Data.Models
{
    public class RegisterUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }

       // [Required]
        //public string UserRole { get; set; } = ""

    }
}
