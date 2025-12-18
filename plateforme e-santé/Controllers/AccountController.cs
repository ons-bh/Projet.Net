using metiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using plateforme_e_santé.Data;
using plateforme_e_santé.DTO;
using plateforme_e_santé.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace plateforme_e_santé.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IConfiguration configuration;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IGenericRepository<Pharmacien> pharmacienRepository;

        public AccountController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, 
            IConfiguration configuration, IGenericRepository<Pharmacien> pharmacienRepository)
        {

            this.userManager = userManager;
            this.roleManager = roleManager;
            this.configuration = configuration;
            this.pharmacienRepository = pharmacienRepository;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (registerDTO.Password != registerDTO.ConfirmPassword)
                return BadRequest("Les mots de passe ne correspondent pas");

            if (await userManager.FindByNameAsync(registerDTO.UserName) != null)
            {
                return BadRequest("User already exists");
            }
            ApplicationUser ApplicationUser = new ApplicationUser
            {
                UserName = registerDTO.UserName,
                Email = registerDTO.Email

            };
            var result = await userManager.CreateAsync(ApplicationUser, registerDTO.Password);

            if (result.Succeeded)
            {
                return Ok("User registered successfully");
            }
            return BadRequest("erreur");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO login)
        {
            var user = await userManager.FindByEmailAsync(login.Email);
            if (user == null)
            {
                return Unauthorized("Invalid email or password");
            }

            if (await userManager.CheckPasswordAsync(user, login.Password))
            {
                var pharmaciens = await pharmacienRepository.FindAsync(p => p.Email == login.Email);
                var pharmacien = pharmaciens.FirstOrDefault();

                if (pharmacien == null)
                {
                    return Unauthorized("Aucun pharmacien associé à cet utilisateur.");
                }
                var claims = new List<Claim>();
                claims.Add(new Claim(ClaimTypes.Email, user.Email));
                claims.Add(new Claim(ClaimTypes.Name, user.UserName));
                claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));
                claims.Add(new Claim("PharmacienId", pharmacien.Id.ToString())); // ← AJOUT IMPORTANT

                claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:SecretKey"]));
                var sc = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                var token = new JwtSecurityToken(claims: claims, issuer: configuration["JWT:Issuer"],
                    audience: configuration["JWT:Audience"],
                    expires: DateTime.Now.AddHours(1), signingCredentials: sc);
                var _token = new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token),
                    expiration = token.ValidTo,
                    email = login.Email,
                    pharmacienId = pharmacien.Id
                };
                return Ok(_token);
            }
            return Unauthorized("Invalid Email or password");

        }
        [Authorize]
        [HttpGet("userinfo")]
        public IActionResult UserInfo()
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;
            if (identity == null || !identity.IsAuthenticated)
                return Unauthorized();

            var email = identity.FindFirst(ClaimTypes.Email)?.Value;
            var name = identity.FindFirst(ClaimTypes.Name)?.Value;
            var userId = identity.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            return Ok(new
            {
                Email = email,
                Name = name,
                UserId = userId,
               
            });
        }
        [Authorize] 
        [HttpGet("users")]
        public IActionResult GetAllUsers()
        {
            var users = userManager.Users
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.Email
                })
                .ToList();

            return Ok(users);
        }

        [HttpDelete("delete/{userId}")]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest("L'identifiant de l'utilisateur est requis");

            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound("Utilisateur introuvable");
            }

            var result = await userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                return Ok("Utilisateur supprimé avec succès");
            }

            return BadRequest(new { errors = result.Errors });
        }

    }
}

    
