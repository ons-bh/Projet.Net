using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metiers
{
    public class OrdonnanceMedicament
    {
        [Key]
        public int Id { get; set; }

        [StringLength(200)]
        public string? Traitement { get; set; }

        [StringLength(100)]
        public string? Duree { get; set; }

        // Foreign Keys
        public int OrdonnanceId { get; set; }
        [ForeignKey("OrdonnanceId")]
        public virtual Ordonnance Ordonnance { get; set; }

        public int MedicamentId { get; set; }
        [ForeignKey("MedicamentId")]
        public virtual Medicament Medicament { get; set; }


    }
}
