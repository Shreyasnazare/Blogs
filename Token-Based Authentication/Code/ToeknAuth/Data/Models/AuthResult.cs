namespace TokenAuth.Data.Models
{
    public class AuthResult
    {
        public string Token { get; set; } 
        public DateTime ExpireAt { get; set; }

        public string Refreshtoken { get; set; }
    }
}
