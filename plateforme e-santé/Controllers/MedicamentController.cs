using metiers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using plateforme_e_santé.DTO;
using plateforme_e_santé.Repositories;

namespace plateforme_e_santé.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicamentController : ControllerBase
    {
        private readonly IGenericRepository<Medicament> _repository;

        private readonly IWebHostEnvironment _environment;

        public MedicamentController(IGenericRepository<Medicament> repository, IWebHostEnvironment environment)
        {
            _repository = repository;
            _environment = environment;
        }

        // GET: api/Medicament
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicamentDTO>>> GetAllMedicaments()
        {
            var medicaments = await _repository.GetAllAsync();
            var medicamentsDTO = medicaments.Select(m => new MedicamentDTO
            {
                Id = m.Id,
                Nom = m.Nom,
                Reference = m.Reference,
                Description = m.Description,
                QuantiteEnStock= m.QuantiteEnStock,
                Prix = m.Prix,
                ImageUrl = m.ImageUrl
            });
            return Ok(medicamentsDTO);
        }

       
        [HttpGet("{id}")]
        public async Task<ActionResult<MedicamentDTO>> GetMedicament(int id)
        {
            var medicament = await _repository.GetByIdAsync(id);
            if (medicament == null)
                return NotFound();

            var medicamentDTO = new MedicamentDTO
            {
                Id = medicament.Id,
                Nom = medicament.Nom,
                Reference = medicament.Reference,
                Description = medicament.Description,
                QuantiteEnStock= medicament.QuantiteEnStock,
                Prix = medicament.Prix,
                ImageUrl = medicament.ImageUrl
            };
            return Ok(medicamentDTO);
        }

        
        [HttpPost]
        public async Task<ActionResult<MedicamentDTO>> CreateMedicament([FromForm] MedicamentDTO medicamentDTO)
        {
            string imageUrl = null;

            // Gestion de l'upload de l'image
            if (medicamentDTO.ImageFile != null)
            {
                imageUrl = await SaveImageAsync(medicamentDTO.ImageFile);
            }


            var medicament = new Medicament
            {
                Nom = medicamentDTO.Nom,
                Reference = medicamentDTO.Reference,
                Description = medicamentDTO.Description,
                QuantiteEnStock= medicamentDTO.QuantiteEnStock,
                Prix = medicamentDTO.Prix,
                ImageUrl = imageUrl
            };

            var createdMedicament = await _repository.AddAsync(medicament);

            var resultDTO = new MedicamentDTO
            {
                Id = createdMedicament.Id,
                Nom = createdMedicament.Nom,
                Reference = createdMedicament.Reference,
                Description = createdMedicament.Description,
                QuantiteEnStock= createdMedicament.QuantiteEnStock,
                Prix = createdMedicament.Prix,
                ImageUrl = createdMedicament.ImageUrl
            };

            return CreatedAtAction(nameof(GetMedicament), new { id = resultDTO.Id }, resultDTO);
        }

        
        [HttpPut("{id}")]
        public async Task<ActionResult<MedicamentDTO>> UpdateMedicament(int id, [FromForm] MedicamentDTO medicamentDTO)
        {
            var existingMedicament = await _repository.GetByIdAsync(id);
            if (existingMedicament == null)
                return NotFound();

            // Supprimer l'ancienne image si une nouvelle est fournie
            if (medicamentDTO.ImageFile != null)
            {
                if (!string.IsNullOrEmpty(existingMedicament.ImageUrl))
                    DeleteImage(existingMedicament.ImageUrl);

                existingMedicament.ImageUrl = await SaveImageAsync(medicamentDTO.ImageFile);
            }


            existingMedicament.Nom = medicamentDTO.Nom;
            existingMedicament.Reference = medicamentDTO.Reference;
            existingMedicament.Description = medicamentDTO.Description;
            existingMedicament.QuantiteEnStock = medicamentDTO.QuantiteEnStock;
            existingMedicament.Prix = medicamentDTO.Prix;

            var updatedMedicament = await _repository.UpdateAsync(existingMedicament);

            var resultDTO = new MedicamentDTO
            {
                Id = updatedMedicament.Id,
                Nom = updatedMedicament.Nom,
                Reference = updatedMedicament.Reference,
                Description = updatedMedicament.Description,
                QuantiteEnStock = updatedMedicament.QuantiteEnStock,
                Prix = updatedMedicament.Prix,
                ImageUrl = updatedMedicament.ImageUrl
            };

            return Ok(resultDTO);
        }

   
      [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteMedicament(int id)
        {
            var medicament = await _repository.GetByIdAsync(id);
            if (medicament == null)
                return NotFound();

            // Supprimer l'image associée
            if (!string.IsNullOrEmpty(medicament.ImageUrl))
            {
                DeleteImage(medicament.ImageUrl);
            }

            var result = await _repository.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }

        // Méthode privée pour sauvegarder l'image
        private async Task<string> SaveImageAsync(IFormFile image)
        {
            if (image == null || image.Length == 0)
                return null;

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "Images", "Medicaments");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using var fileStream = new FileStream(filePath, FileMode.Create);
            await image.CopyToAsync(fileStream);

            return $"{Request.Scheme}://{Request.Host}/Images/Medicaments/{uniqueFileName}";

        }


        private void DeleteImage(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
                return;

            var filePath = Path.Combine(_environment.WebRootPath, imageUrl.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }

       
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<MedicamentDTO>>> SearchMedicaments([FromQuery] string nom)
        {
            if (string.IsNullOrWhiteSpace(nom))
                return BadRequest("Le paramètre 'nom' est obligatoire.");

            var medicaments = await _repository.FindAsync(m => m.Nom.Contains(nom));

            if (!medicaments.Any())
                return NotFound("Aucun médicament trouvé.");

            var medicamentsDTO = medicaments.Select(m => new MedicamentDTO
            {
                Id = m.Id,
                Nom = m.Nom,
                Reference = m.Reference,
                Description = m.Description,
                QuantiteEnStock = m.QuantiteEnStock,
                Prix = m.Prix,
                ImageUrl = m.ImageUrl
            });

            return Ok(medicamentsDTO);
        }

       



    }
}
