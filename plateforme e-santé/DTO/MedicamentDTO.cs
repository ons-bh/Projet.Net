using System.ComponentModel.DataAnnotations;

namespace plateforme_e_santé.DTO
{
    public class MedicamentDTO
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nom { get; set; }

        [StringLength(50)]
        public string? Reference { get; set; }

        public string? Description { get; set; }
        public int QuantiteEnStock { get; set; }

        public decimal Prix { get; set; }
        public string? ImageUrl { get; set; }
        // ICI : CE FICHIER SERT POUR L'UPLOAD
        public IFormFile? ImageFile { get; set; }
    }
}
