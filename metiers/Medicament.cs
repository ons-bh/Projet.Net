
using System.ComponentModel.DataAnnotations;


namespace metiers
{
    public  class Medicament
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


        public virtual ICollection<OrdonnanceMedicament> OrdonnanceMedicaments { get; set; }
    }
}
