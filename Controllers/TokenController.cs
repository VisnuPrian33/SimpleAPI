using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SimpleAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SimpleAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly F1teamContext _context;
        private readonly IConfiguration _config;

        public TokenController(F1teamContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost]
        public async Task<IActionResult> Post(User userData)
        {
            if (userData != null && !string.IsNullOrEmpty(userData.UserName))
            {
                var user = await GetUser(userData.UserName, userData.Role);
                if (user != null)
                {
                    // 🔑 Create key
                    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["TokenKey"]));
                    var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                    // 🔑 Claims
                    var claims = new List<Claim>
                    {
                        new Claim(JwtRegisteredClaimNames.Sub, user.UserName!),
                        new Claim(ClaimTypes.Role, user.Role!)
                    };

                    // 🔑 Token
                    var tokenDescription = new SecurityTokenDescriptor
                    {
                        Subject = new ClaimsIdentity(claims),
                        Expires = DateTime.Now.AddDays(2),
                        SigningCredentials = cred,
                        Issuer = _config["Jwt:Issuer"],
                        Audience = _config["Jwt:Audience"]
                    };

                    var tokenHandler = new JwtSecurityTokenHandler();
                    var myToken = tokenHandler.CreateToken(tokenDescription);
                    var token = tokenHandler.WriteToken(myToken);

                    return Ok(new { token });
                }
                else
                {
                    return BadRequest("Invalid credentials");
                }
            }
            else
            {
                return BadRequest("Invalid request data");
            }
        }

        private async Task<User?> GetUser(string username, string role)
        {
            return await _context.Users.FirstOrDefaultAsync(u =>
                u.UserName == username &&
              
                u.Role == role);
        }
    }
}
