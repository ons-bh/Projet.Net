using metiers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using plateforme_e_santé.DTO;
using plateforme_e_santé.Repositories;

namespace plateforme_e_santé.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IGenericRepository<Patient> _patientRepository;

        public PatientController(IGenericRepository<Patient> patientRepository)
        {
            _patientRepository = patientRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllPatients()
        {
            var patients = await _patientRepository.GetAllAsync();
            return Ok(patients);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var patient = await _patientRepository.GetByIdAsync(id);
            if (patient == null)
            {
                return NotFound();
            }
            return Ok(patient);
        }
        [HttpPost]
        public async Task<IActionResult> CreatePatient([FromBody] PatientDTO dto)
        {
            // Vérifier si patient existe déjà
            var existingPatient = await _patientRepository.FindAsync(p => p.CIN == dto.CIN);
            if (existingPatient.Any())
            {
                return BadRequest("Patient avec ce CIN existe déjà");
            }

            // Convertir DTO → Entity
            var patient = new Patient
            {
                CIN = dto.CIN,
                Nom = dto.Nom,
                Prenom = dto.Prenom,
                DateNaissance = dto.DateNaissance,
                Sexe = dto.Sexe,
                Age = dto.Age,
                Telephone = dto.Telephone,
                Adresse = dto.Adresse
            };

            var createdPatient = await _patientRepository.AddAsync(patient);

            // Convertir Entity → DTO pour la réponse
            var patientDto = new PatientDTO
            {
                Id = createdPatient.Id,
                CIN = createdPatient.CIN,
                Nom = createdPatient.Nom,
                Prenom = createdPatient.Prenom,
                DateNaissance = createdPatient.DateNaissance,
                Sexe = createdPatient.Sexe,
                Age = createdPatient.Age,
                Telephone = createdPatient.Telephone,
                Adresse = createdPatient.Adresse
            };

            return CreatedAtAction(nameof(GetPatientById), new { id = createdPatient.Id }, patientDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, [FromBody] PatientDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Chercher patient par Id
            var patient = await _patientRepository.GetByIdAsync(id);
            if (patient == null)
                return NotFound("Patient introuvable");

            // Vérifier si le CIN existe déjà pour un autre patient
            var existingPatient = await _patientRepository.FindAsync(p => p.CIN == dto.CIN && p.Id != id);
            if (existingPatient != null)
                return BadRequest("Un autre patient utilise déjà ce CIN");

            // Mise à jour
            patient.CIN = dto.CIN;
            patient.Nom = dto.Nom;
            patient.Prenom = dto.Prenom;
            patient.DateNaissance = dto.DateNaissance;
            patient.Sexe = dto.Sexe;
            patient.Age = dto.Age;
            patient.Telephone = dto.Telephone;
            patient.Adresse = dto.Adresse;

            await _patientRepository.UpdateAsync(patient);

            return Ok("Patient mis à jour avec succès");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            var deleted = await _patientRepository.DeleteAsync(id);

            if (!deleted)
                return NotFound("Patient introuvable");

            return Ok("Patient supprimé avec succès");
        }
     
        [HttpGet("count")]
        public async Task<IActionResult> GetPatientCount()
        {
            var count = await _patientRepository.CountAsync();
            return Ok(count);
        }
        [HttpGet("cin/{cin}")]
        public async Task<IActionResult> GetPatientByCin(string cin)
        {
            if (string.IsNullOrWhiteSpace(cin))
            {
                return BadRequest("Le CIN est requis");
            }

            var patients = await _patientRepository.FindAsync(p => p.CIN == cin);

            if (!patients.Any())
            {
                return NotFound($"Aucun patient trouvé avec le CIN : {cin}");
            }

            var patient = patients.First();
            var patientDto = new PatientDTO
            {
                Id = patient.Id,
                CIN = patient.CIN,
                Nom = patient.Nom,
                Prenom = patient.Prenom,
                DateNaissance = patient.DateNaissance,
                Sexe = patient.Sexe,
                Age = patient.Age,
                Telephone = patient.Telephone,
                Adresse = patient.Adresse
            };

            return Ok(patientDto);
        }
    }
}
