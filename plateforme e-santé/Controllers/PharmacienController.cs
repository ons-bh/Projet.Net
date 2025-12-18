using metiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using plateforme_e_santé.DTO;
using plateforme_e_santé.Repositories;

namespace plateforme_e_santé.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PharmacienController : ControllerBase
    {
        private readonly IGenericRepository<Pharmacien> _pharmacienRepository;
        public PharmacienController(IGenericRepository<Pharmacien> pharmacienRepository)
        {
            _pharmacienRepository = pharmacienRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllPharmaciens()
        {
            var pharmaciens = await _pharmacienRepository.GetAllAsync();
            return Ok(pharmaciens);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPharmacienById(int id)
        {
            var pharmacien = await _pharmacienRepository.GetByIdAsync(id);
            if (pharmacien == null)
            {
                return NotFound();
            }
            return Ok(pharmacien);
        }
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest("Email not found in token");
            }

            var pharmaciens = await _pharmacienRepository.FindAsync(p => p.Email == email);
            var pharmacien = pharmaciens.FirstOrDefault();

            if (pharmacien == null)
            {
                // Fallback: if no pharmacien found with email, maybe return 404
                return NotFound("Pharmacien profile not found for this user");
            }
            return Ok(pharmacien);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] PharmacienDTO updatedPharmacienDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Récupérer l'email depuis le token
            var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
                        ?? User.FindFirst("email")?.Value;

            if (string.IsNullOrEmpty(email))
            {
                return BadRequest(new { message = "Email not found in token" });
            }

            var pharmaciens = await _pharmacienRepository.FindAsync(p => p.Email == email);
            var existingPharmacien = pharmaciens.FirstOrDefault();

            if (existingPharmacien == null)
            {
                return NotFound(new { message = "Pharmacien profile not found" });
            }

            // Mise à jour uniquement des champs modifiables
            existingPharmacien.Nom = updatedPharmacienDto.Nom;
            existingPharmacien.Prenom = updatedPharmacienDto.Prenom;
            existingPharmacien.Telephone = updatedPharmacienDto.Telephone;
            existingPharmacien.DateNaissance = updatedPharmacienDto.DateNaissance;
            // L'email n'est PAS modifié

            await _pharmacienRepository.UpdateAsync(existingPharmacien);

            return Ok(existingPharmacien);
        }
        [HttpPost]
        public async Task<IActionResult> CreatePharmacien(Pharmacien pharmacien)
        {
            var pharmaciens = await _pharmacienRepository.GetAllAsync();
            if (pharmaciens.Any(p => p.Nom == pharmacien.Nom))
            {
                return BadRequest("Pharmacien deja exists");
            }
            var createdPharmacien = await _pharmacienRepository.AddAsync(pharmacien);
            return CreatedAtAction(nameof(GetPharmacienById), new { id = createdPharmacien.Id }, createdPharmacien);
        }
    }
}
