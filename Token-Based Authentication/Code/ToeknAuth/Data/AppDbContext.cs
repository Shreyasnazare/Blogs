using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TokenAuth.Data.Models;

namespace TokenAuth.Data
{
    public class AppDbContext :IdentityDbContext<ApplicationUser>
    {

        //DbContextOptions is a generic class which accepts the Class name as parameter
        //base will call the ctor of parent class
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<RefreshToken> RefreshTokens {  get; set; } 
      
    }
}
