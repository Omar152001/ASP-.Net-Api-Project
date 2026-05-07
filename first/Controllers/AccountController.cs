using first.models.context;
using first.models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace first.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;

        public AccountController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        [HttpPost("register-Admin")]
        public async Task<IActionResult> RegisterAdmin([FromBody] RegisterDto model)
        {
            if (ModelState.IsValid)
            {
                var user = new AppUser
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    Address = model.Address
                };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Admin");
                    return Ok("Admin registered successfully");
                }
                else
                {
                    return BadRequest(result.Errors);
                }
            }
            return BadRequest(ModelState);
        }

        [HttpPost("register-Student")]
        public async Task<IActionResult> RegisterStudent([FromBody] RegisterDto model)
        {
            if (ModelState.IsValid)
            {
                var user = new AppUser
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    Address = model.Address
                };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Student");
                    return Ok("Student registered successfully");
                }
                else
                {
                    return BadRequest(result.Errors);
                }
            }
            return BadRequest(ModelState);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                AppUser user = await _userManager.FindByNameAsync(model.UserName);

                if (user != null)
                {
                    bool found = await _userManager.CheckPasswordAsync(user, model.Password);

                    if (found)
                    {
                        List<Claim> userClaims = new List<Claim>();

                        userClaims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));

                        userClaims.Add(new Claim(ClaimTypes.Name, user.UserName));

                        userClaims.Add(new Claim(JwtRegisteredClaimNames.Jti,
                            Guid.NewGuid().ToString()));

                        // get user roles
                        var roles = await _userManager.GetRolesAsync(user);

                        // add roles to token
                        foreach (var role in roles)
                        {
                            userClaims.Add(new Claim(ClaimTypes.Role, role));
                        }

                        SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:key"]));

                        SigningCredentials signCred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                        JwtSecurityToken myToken = new JwtSecurityToken(

                            issuer: _configuration["Jwt:issuer"],

                            audience: _configuration["Jwt:audience"],

                            expires: DateTime.Now.AddMinutes(
                                int.Parse(_configuration["Jwt:ExpireMinutes"])),

                            claims: userClaims,

                            signingCredentials: signCred
                        );

                        string refreshToken = Guid.NewGuid().ToString();

                        user.RefreshToken = refreshToken;

                        user.RefreshTokenExpiryTime = DateTime.Now.AddDays(1);

                        await _userManager.UpdateAsync(user);

                        return Ok(new
                        {
                            token = new JwtSecurityTokenHandler()
                                .WriteToken(myToken),

                            expire = myToken.ValidTo,

                            refreshToken = refreshToken,

                            refreshTokenExpire =
                                user.RefreshTokenExpiryTime,

                            roles = roles
                        });
                    }
                    else
                    {
                        ModelState.AddModelError("", "Invalid UserName Or Password");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Invalid UserName Or Password");
                }

                return BadRequest(ModelState);
            }

            return BadRequest(ModelState);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto model, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                var principal = GetPrincipalFromExpiredToken(model.Token);
                if (principal == null)
                {
                    return BadRequest("Invalid client request");
                }

                var username = principal.Identity!.Name;
                var user = await _userManager.FindByNameAsync(username);
                if (user == null || user.RefreshToken != model.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
                {
                    return BadRequest("Invalid client request");
                }
                var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:key"]));
                var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
                var claims = principal.Claims;
                var tokenOptions = new JwtSecurityToken(
                    issuer: _configuration["Jwt:issuer"],
                    audience: _configuration["Jwt:audience"],
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(int.Parse(_configuration["Jwt:ExpireMinutes"])),
                    signingCredentials: signingCredentials
                );
                var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);
                user.RefreshToken = Guid.NewGuid().ToString();
                user.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);
                await _userManager.UpdateAsync(user);
                var roles = await _userManager.GetRolesAsync(user);
                return Ok(new
                {
                    token = tokenString,
                    expire = tokenOptions.ValidTo,
                    refreshToken = user.RefreshToken,
                    refreshTokenExpire = user.RefreshTokenExpiryTime,
                    roles = roles
                });
            }
            return BadRequest(ModelState);
        }

        private ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidAudience = _configuration["Jwt:audience"],
                ValidateIssuer = true,
                ValidIssuer = _configuration["Jwt:issuer"],
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:key"])),
                ValidateLifetime = false
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
                var jwtSecurityToken = securityToken as JwtSecurityToken;
                if (jwtSecurityToken == null ||
                    !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }
                return principal;
            }
            catch
            {
                return null;
            }
        }


        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null)
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    user.RefreshToken = null;
                    user.RefreshTokenExpiryTime = DateTime.Now;
                    await _userManager.UpdateAsync(user);
                    return Ok("Logged out successfully");
                }
            }
            return BadRequest("User not found");
        }
    }
}