using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Runtime.Serialization.Json;
using System.Security.Claims;
using System.Text;
using TicketingSystem.Application.DTO.AccountDTO;
using TicketingSystem.Infrastructure.Identity;

[Route("api/[controller]")]
[ApiController]
public class AccountController : ControllerBase
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IConfiguration config;
    private readonly RoleManager<IdentityRole> roleManager;

    public AccountController(UserManager<ApplicationUser> userManager , IConfiguration config , RoleManager<IdentityRole> roleManager)
    {
        this.userManager = userManager;
        this.config = config;
        this.roleManager = roleManager;
    }

    [HttpPost("Register")]
    public async Task<IActionResult> Registration(RegisterUserDTO userDTO)
    {
        if (ModelState.IsValid)
        {
            ApplicationUser user = new ApplicationUser();
            user.UserName = userDTO.UserName;
            IdentityResult result =  await userManager.CreateAsync(user, userDTO.Password);
            if (result.Succeeded)
            {
                string role = userDTO.Role ?? "User";
                if(!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
                await userManager.AddToRoleAsync(user, role);
                return Ok(new { message = "Account Added Successfully", username = user.UserName });
            }
            return BadRequest(result.Errors.FirstOrDefault());
        }
        return BadRequest(ModelState);
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login(LoginDTO userDTO)
    {
       if(ModelState.IsValid == true)
       {
           ApplicationUser? user = await userManager.FindByNameAsync(userDTO.Username);
           if(user != null)
           {
               bool found =  await userManager.CheckPasswordAsync(user, userDTO.Password);
               if (found)
               {
                    // Claims Token.
                    var claims = new List<Claim>();
                    claims.Add(new Claim(ClaimTypes.Name , user.UserName!));
                    claims.Add(new Claim(ClaimTypes.NameIdentifier , user.Id));
                    claims.Add(new Claim(JwtRegisteredClaimNames.Jti ,Guid.NewGuid().ToString()));

                    // Get Role.
                    var roles = await userManager.GetRolesAsync(user);
                    foreach(var role in roles)
                    {
                        claims.Add(new Claim(ClaimTypes.Role , role));
                    }

                    var secretKey = config["JWT:SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is missing");
                    SecurityKey securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
                    SigningCredentials signincred = new SigningCredentials(securityKey,SecurityAlgorithms.HmacSha256);

                    // Create Token.
                    JwtSecurityToken myToken = new JwtSecurityToken(
                        issuer: config["JWT:ValidIssuer"],
                        audience: config["JWT:ValidAudience"],
                        claims: claims,
                        expires: DateTime.Now.AddHours(1),
                        signingCredentials: signincred
                    );
                    return Ok(new {
                        token = new JwtSecurityTokenHandler().WriteToken(myToken),
                        expiration = myToken.ValidTo
                    });
               }
           }
           return Unauthorized();
       }
       return Unauthorized();
    }
}