using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metiers
{
    public class Ordonnance
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        public string? Code { get; set; }

        public string? Description { get; set; }
        [DataType(DataType.Date)]

        public DateTime DateOrdonnance { get; set; }
        public bool EstDelivree { get; set; }
        [DataType(DataType.Date)]
        public DateTime? DateDelivrance { get; set; }

        // Foreign Keys
        public int PatientId { get; set; }
        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }

        public int PharmacienId { get; set; }
        [ForeignKey("PharmacienId")]
        public virtual Pharmacien Pharmacien { get; set; }

        public virtual ICollection<OrdonnanceMedicament> OrdonnanceMedicaments { get; set; }
    



}
}
