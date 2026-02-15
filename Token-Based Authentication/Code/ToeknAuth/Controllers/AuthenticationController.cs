using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TokenAuth.Data;
using TokenAuth.Data.Models;

namespace TokenAuth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   
    public class AuthenticationController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDbContext _appDbContext;
        private readonly IConfiguration _configuration;
        private readonly TokenValidationParameters _tokenValidationParameters;
        public AuthenticationController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager,
            AppDbContext appDbContext, IConfiguration configuration, TokenValidationParameters tokenValidationParameters)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _appDbContext = appDbContext;
            _configuration = configuration;
            _tokenValidationParameters = tokenValidationParameters;
        }

        [HttpPost("register-user")]
        public async Task<IActionResult> Register(RegisterUser oUserRegister)
        {
            try
            {
                if (!ModelState.IsValid) {
                    return BadRequest("Please provide requried fields");
                }

                var userExists = await _userManager.FindByEmailAsync(oUserRegister.Email);
                if (userExists != null)
                {
                    return BadRequest($"User {oUserRegister.Email} already exists");
                }

                ApplicationUser newUser = new ApplicationUser()
                {
                    FirstName = oUserRegister.FirstName,
                    LastName = oUserRegister.LastName,
                    Email = oUserRegister.Email,
                    UserName = oUserRegister.UserName,
                    SecurityStamp = Guid.NewGuid().ToString()
               
                  
                };

                var result = await _userManager.CreateAsync(newUser, oUserRegister.Password);
                if (result.Succeeded) {
                    return Ok("User Created");
                }
                return BadRequest("User cannot be created");

            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpPost("LoginUser")]
        public async Task<IActionResult> Login(Login oReq)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Please provide all required fields");
                }

                var userExists = await _userManager.FindByEmailAsync(oReq.Email);
                if (userExists != null && await _userManager.CheckPasswordAsync(userExists, oReq.Password))
                {

                    var tokenValue = await GenerateJWTTokenAsync(userExists,null);
                    return Ok(tokenValue);
                }
                return Unauthorized();

            }
            catch (Exception)
            {

                throw;
            }
        }

        private async Task<AuthResult> GenerateJWTTokenAsync(ApplicationUser user, RefreshToken rToken)
        {
            try
            {
                var authClaims = new List<Claim> {

                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, user.Email)
                };
                 // get the signing key similar to what we defined in program.cs
                var authSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_configuration["JWT:Secret"]));

                var token = new JwtSecurityToken
                (
                    issuer: _configuration["JWT:Issuer"],
                    audience: _configuration["JWT:Audience"],
                    expires: DateTime.UtcNow.AddMinutes(1),
                    claims: authClaims,
                    signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)

                 );

                var jwtTokien = new JwtSecurityTokenHandler().WriteToken(token);

                if (rToken != null)
                {
                    var rTokenresponse = new AuthResult()
                    {
                        Token = jwtTokien,
                        ExpireAt = token.ValidTo,
                        Refreshtoken = rToken.Token
                    };

                    return rTokenresponse;
                }
                var refreshToken = new RefreshToken() {
                    JWTId = token.Id,
                    IsRevoked = false,
                    UserID = user.Id,
                    DateAdded = DateTime.UtcNow,
                    DateExpire = DateTime.UtcNow.AddMonths(6), // refresh token  Valid for 6 months 
                    Token = Guid.NewGuid().ToString() + "-" + Guid.NewGuid().ToString()

                };

                await _appDbContext.RefreshTokens.AddAsync(refreshToken);
                await _appDbContext.SaveChangesAsync();
                var response = new AuthResult()
                {
                    Token = jwtTokien,
                    ExpireAt = token.ValidTo,
                    Refreshtoken = refreshToken.Token
                };

                return response;
                
            }

            catch (Exception)
            {

                throw;
            }
        }



        [HttpPost("RefreshUserToken")]
        public async Task<IActionResult> RefreshUserToken(RefreshTokenRequest oReq)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Please provide all required fields");
                }

                var result = await VerifyandGenerateTokenAsync(oReq);
                return Ok(result);

            }
            catch (Exception)
            {

                throw;
            }
        }

        private async Task<AuthResult> VerifyandGenerateTokenAsync(RefreshTokenRequest oReq)
        {
            try
            {
                var JWTTokenHandler = new JwtSecurityTokenHandler();
                var storedToken = await _appDbContext.RefreshTokens.FirstOrDefaultAsync(x => x.Token == oReq.RefreshToken);
                var dbUser = await _userManager.FindByIdAsync(storedToken.UserID);
                try
                {
                    var tokenCheckresult = JWTTokenHandler.ValidateToken(oReq.Token, _tokenValidationParameters, out var validatedToken);
                    return await GenerateJWTTokenAsync(dbUser, storedToken);
                }
                catch (SecurityTokenExpiredException)
                {

                    if (storedToken.DateExpire >= DateTime.UtcNow)
                    {
                      return await  GenerateJWTTokenAsync(dbUser, storedToken);
                    }
                    else
                    {
                        return await  GenerateJWTTokenAsync(dbUser, null);
                    }
                }
               
            }
            catch (Exception)
            {

                throw;
            }
        }
    }



}
