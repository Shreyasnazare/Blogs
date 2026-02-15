using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TokenAuth.Data.Models
{
    public class RefreshToken
    {
        [Key]  // primary key
        public int Id { get; set; }

        public string Token { get; set; }

        public string JWTId { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime DateAdded { get; set; }
        public DateTime DateExpire { get; set; }

        public string UserID { get; set; }

        [ForeignKey(nameof(UserID))]   // User id here is the Property of RefreshToken 
                                       //By default, Entity Framework assumes that the foreign key (UserID) refers to the primary key of the related entity, unless you tell it otherwise.
                                       //RefreshToken.UserID → foreign key
                                       //ApplicationUser.Id → primary key of the ApplicationUser table


        public ApplicationUser User { get; set; }

    }

    public class RefreshTokenRequest {
        [Required]
        public string Token { get; set; }

        [Required]
        public string RefreshToken { get; set; }
    }
}
