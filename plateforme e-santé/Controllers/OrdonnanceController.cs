using metiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using plateforme_e_santé.Data;
using plateforme_e_santé.DTO;
using plateforme_e_santé.Repositories;

namespace plateforme_e_santé.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdonnanceController : ControllerBase
    {
        private readonly IGenericRepository<Ordonnance> ordonnanceRepository;
        private readonly IGenericRepository<Patient> patientRepository;
        private readonly IGenericRepository<Medicament> medicamentRepository;
        private readonly IGenericRepository<OrdonnanceMedicament> ordMedRepository;
        private readonly IGenericRepository<Pharmacien> pharmacienRepository;
        private readonly ApplicationContext _context; // Ajout du contexte

        public OrdonnanceController(
            IGenericRepository<Ordonnance> ordonnanceRepository,
            IGenericRepository<Patient> patientRepository,
            IGenericRepository<Medicament> medicamentRepository,
            IGenericRepository<OrdonnanceMedicament> ordMedRepository,
            IGenericRepository<Pharmacien> pharmacienRepository,
            ApplicationContext context) 
        {
            this.ordonnanceRepository = ordonnanceRepository;
            this.patientRepository = patientRepository;
            this.medicamentRepository = medicamentRepository;
            this.ordMedRepository = ordMedRepository;
            this.pharmacienRepository = pharmacienRepository;
            _context = context;
        }

        private int GetCurrentPharmacienId()
        {
            var pharmacienIdClaim = User.FindFirst("PharmacienId")?.Value;
            if (string.IsNullOrEmpty(pharmacienIdClaim))
                throw new UnauthorizedAccessException("Pharmacien non identifié.");

            return int.Parse(pharmacienIdClaim);
        }

        [HttpGet]
        public async Task<IActionResult> GetMyOrdonnances()
        {
            try
            {
                var pharmacienId = GetCurrentPharmacienId();

                // Utiliser directement le contexte avec ThenInclude
                var ordonnances = await _context.Set<Ordonnance>()
                    .Include(o => o.Patient)
                    .Include(o => o.Pharmacien)
                    .Include(o => o.OrdonnanceMedicaments)
                        .ThenInclude(om => om.Medicament) 
                    .Where(o => o.PharmacienId == pharmacienId)
                    .ToListAsync();

                return Ok(ordonnances);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrdonnanceById(int id)
        {
            try
            {
                var pharmacienId = GetCurrentPharmacienId();

                // Utiliser directement le contexte avec ThenInclude
                var ordonnance = await _context.Set<Ordonnance>()
                    .Include(o => o.Patient)
                    .Include(o => o.Pharmacien)
                    .Include(o => o.OrdonnanceMedicaments)
                        .ThenInclude(om => om.Medicament) // ← IMPORTANT : Charge les médicaments
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (ordonnance == null)
                    return NotFound($"Ordonnance avec ID {id} introuvable.");

                // Vérifier que l'ordonnance appartient au pharmacien connecté
                if (ordonnance.PharmacienId != pharmacienId)
                    return Forbid();

                return Ok(ordonnance);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrdonnance([FromBody] OrdonnanceDTO dto)
        {
            try
            {
                var pharmacienId = GetCurrentPharmacienId();

                if (dto == null)
                    return BadRequest("Données invalides : DTO vide.");

                if (!await patientRepository.ExistsAsync(dto.PatientId))
                    return BadRequest("Patient introuvable.");

                if (dto.Medicaments == null || !dto.Medicaments.Any())
                    return BadRequest("La liste des médicaments ne peut pas être vide.");

                foreach (var m in dto.Medicaments)
                {
                    if (!await medicamentRepository.ExistsAsync(m.MedicamentId))
                        return BadRequest($"Médicament introuvable : ID {m.MedicamentId}");
                }

                if (dto.DateOrdonnance == DateTime.MinValue)
                {
                    dto.DateOrdonnance = DateTime.Now;
                }

                var ordonnance = new Ordonnance
                {
                    Code = dto.Code,
                    Description = dto.Description,
                    DateOrdonnance = dto.DateOrdonnance,
                    PatientId = dto.PatientId,
                    PharmacienId = pharmacienId,
                    EstDelivree = false,
                    DateDelivrance = null
                };

                var createdOrdonnance = await ordonnanceRepository.AddAsync(ordonnance);

                foreach (var item in dto.Medicaments)
                {
                    var om = new OrdonnanceMedicament
                    {
                        OrdonnanceId = createdOrdonnance.Id,
                        MedicamentId = item.MedicamentId,
                        Traitement = item.Traitement,
                        Duree = item.Duree
                    };

                    await ordMedRepository.AddAsync(om);
                }

                return Ok(new
                {
                    message = "Ordonnance créée avec succès.",
                    ordonnanceId = createdOrdonnance.Id
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Erreur serveur : " + ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrdonnance(int id, [FromBody] OrdonnanceDTO dto)
        {
            try
            {
                var pharmacienId = GetCurrentPharmacienId();

                if (dto == null)
                    return BadRequest("Données invalides : DTO vide.");

                var existingOrdonnance = await ordonnanceRepository.GetByIdAsync(id);
                if (existingOrdonnance == null)
                    return NotFound($"Ordonnance avec ID {id} introuvable.");

                if (existingOrdonnance.PharmacienId != pharmacienId)
                    return Forbid();

                if (!await patientRepository.ExistsAsync(dto.PatientId))
                    return BadRequest("Patient introuvable.");

                if (dto.Medicaments == null || !dto.Medicaments.Any())
                    return BadRequest("La liste des médicaments ne peut pas être vide.");

                foreach (var m in dto.Medicaments)
                {
                    if (!await medicamentRepository.ExistsAsync(m.MedicamentId))
                        return BadRequest($"Médicament introuvable : ID {m.MedicamentId}");
                }

                existingOrdonnance.Code = dto.Code;
                existingOrdonnance.Description = dto.Description;
                existingOrdonnance.DateOrdonnance = dto.DateOrdonnance;
                existingOrdonnance.PatientId = dto.PatientId;
                existingOrdonnance.EstDelivree = dto.EstDelivree;
                existingOrdonnance.DateDelivrance = dto.DateDelivrance;

                await ordonnanceRepository.UpdateAsync(existingOrdonnance);

                var existingMedicaments = await ordMedRepository.FindAsync(om => om.OrdonnanceId == id);
                foreach (var om in existingMedicaments)
                {
                    await ordMedRepository.DeleteAsync(om.Id);
                }

                foreach (var item in dto.Medicaments)
                {
                    var om = new OrdonnanceMedicament
                    {
                        OrdonnanceId = existingOrdonnance.Id,
                        MedicamentId = item.MedicamentId,
                        Traitement = item.Traitement,
                        Duree = item.Duree
                    };

                    await ordMedRepository.AddAsync(om);
                }

                return Ok(new
                {
                    message = "Ordonnance mise à jour avec succès.",
                    ordonnanceId = existingOrdonnance.Id
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Erreur serveur : " + ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrdonnance(int id)
        {
            try
            {
                var pharmacienId = GetCurrentPharmacienId();

                var ordonnance = await ordonnanceRepository.GetByIdAsync(id);
                if (ordonnance == null)
                    return NotFound($"Ordonnance avec ID {id} introuvable.");

                if (ordonnance.PharmacienId != pharmacienId)
                    return Forbid();

                var ordonnanceMedicaments = await ordMedRepository.FindAsync(om => om.OrdonnanceId == id);
                foreach (var om in ordonnanceMedicaments)
                {
                    await ordMedRepository.DeleteAsync(om.Id);
                }

                var deleted = await ordonnanceRepository.DeleteAsync(id);

                if (!deleted)
                    return StatusCode(500, "Erreur lors de la suppression de l'ordonnance.");

                return Ok(new
                {
                    message = "Ordonnance supprimée avec succès.",
                    ordonnanceId = id
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Erreur serveur : " + ex.Message);
            }
        }

        // Nouvelle méthode pour délivrer une ordonnance
        [HttpPost("{id}/delivrer")]
        public async Task<IActionResult> DelivrerOrdonnance(int id)
        {
            try
            {
                var pharmacienId = GetCurrentPharmacienId();

                // Récupérer l'ordonnance avec tous les médicaments
                var ordonnance = await _context.Set<Ordonnance>()
                    .Include(o => o.OrdonnanceMedicaments)
                        .ThenInclude(om => om.Medicament)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (ordonnance == null)
                    return NotFound(new { message = $"Ordonnance avec ID {id} introuvable." });

                // Vérifier que l'ordonnance appartient au pharmacien connecté
                if (ordonnance.PharmacienId != pharmacienId)
                    return Forbid();

                // Vérifier si déjà délivrée
                if (ordonnance.EstDelivree)
                    return BadRequest(new { message = "Cette ordonnance a déjà été délivrée." });

                // Vérifier les stocks disponibles
                var medicamentsManquants = new List<string>();

                foreach (var om in ordonnance.OrdonnanceMedicaments)
                {
                    if (om.Medicament == null)
                    {
                        medicamentsManquants.Add($"Médicament ID {om.MedicamentId} introuvable");
                        continue;
                    }

                    if (om.Medicament.QuantiteEnStock < 1)
                    {
                        medicamentsManquants.Add($"{om.Medicament.Nom} (Stock disponible: {om.Medicament.QuantiteEnStock})");
                    }
                }

                // Si des médicaments ont un stock insuffisant
                if (medicamentsManquants.Any())
                {
                    return BadRequest(new
                    {
                        message = "Stock insuffisant pour les médicaments suivants :",
                        medicaments = medicamentsManquants
                    });
                }

                // Tout est OK : diminuer les stocks de 1 unité pour chaque médicament
                foreach (var om in ordonnance.OrdonnanceMedicaments)
                {
                    om.Medicament.QuantiteEnStock -= 1;
                    await medicamentRepository.UpdateAsync(om.Medicament);
                }

                // Marquer l'ordonnance comme délivrée
                ordonnance.EstDelivree = true;
                ordonnance.DateDelivrance = DateTime.Now;
                await ordonnanceRepository.UpdateAsync(ordonnance);

                return Ok(new
                {
                    message = "Ordonnance délivrée avec succès",
                    ordonnanceId = ordonnance.Id,
                    dateDelivrance = ordonnance.DateDelivrance
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Erreur serveur : {ex.Message}" });
            }
        }

       
    }
}