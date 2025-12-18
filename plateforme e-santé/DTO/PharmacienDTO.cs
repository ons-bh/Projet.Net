using System.ComponentModel.DataAnnotations;

namespace plateforme_e_santé.DTO
{
    public class PharmacienDTO
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nom { get; set; }

        [Required, StringLength(100)]
        public string Prenom { get; set; }

       

        public DateTime? DateNaissance { get; set; }

        [StringLength(20)]
        public string Telephone { get; set; }
    }
}
