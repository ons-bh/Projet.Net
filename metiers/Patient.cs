using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace metiers
{
    public class Patient
    {
        [Key]
        public int Id { get; set; }

        [StringLength(20)]
        public string CIN { get; set; }

        [Required, StringLength(100)]
        public string Nom { get; set; }

        [Required, StringLength(100)]
        public string Prenom { get; set; }

        [DataType(DataType.Date)]
        public DateOnly DateNaissance { get; set; }
        public string Sexe { get; set; }
        public int Age { get; set; }

        [StringLength(20)]
        public string? Telephone { get; set; }

        public string? Adresse { get; set; }

        public virtual ICollection<Ordonnance> Ordonnances { get; set; }
   
    }
}
