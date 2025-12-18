using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace plateforme_e_santé.DTO
{
    public class PatientDTO
    {
        public int Id { get; set; }
        public string CIN { get; set; }

        public string Nom { get; set; }
        public string Prenom { get; set; }

        public DateOnly DateNaissance { get; set; }
        public string Sexe { get; set; }
        public int Age { get; set; }
        public string Adresse { get; set; }
        public string Telephone { get; set; }
    }
}
