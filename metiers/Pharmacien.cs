using System.ComponentModel.DataAnnotations;

namespace metiers
{
    public class Pharmacien
    {

        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nom { get; set; }

        [Required, StringLength(100)]
        public string Prenom { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

     

        public DateTime? DateNaissance { get; set; }

        [StringLength(20)]
        public string Telephone { get; set; }

        public virtual ICollection<Ordonnance> Ordonnances { get; set; }

      



    }
}
