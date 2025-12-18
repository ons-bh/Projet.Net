using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace plateforme_e_santé.DTO
{
    public class OrdonnanceDTO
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
        public int PatientId { get; set; }
        public int PharmacienId { get; set; }

        public ICollection<OrdonnanceMedicamentDTO>? Medicaments { get; set; }
    }
}
