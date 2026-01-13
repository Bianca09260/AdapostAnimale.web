using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdapostAnimale.web.Models
{
    public class Member
    {
        public int ID { get; set; }

        [Display(Name = "Prenume")]
        [RegularExpression(@"^[A-Z]+[a-zA-Z\s-]*$", ErrorMessage = "Prenumele trebuie sa inceapa cu majuscula ")]
        [StringLength(30, MinimumLength = 3)]
        public string? FirstName { get; set; }

        [Display(Name = "Nume")]
        [RegularExpression(@"^[A-Z]+[a-zA-Z\s-]*$", ErrorMessage = "Numele trebuie sa inceapa cu majuscula")]
        [StringLength(30, MinimumLength = 3)]
        public string? LastName { get; set; }

        [Display(Name = "Adresa")]
        [StringLength(70)]
        public string? Address { get; set; }

        public string Email { get; set; }

        [Display(Name = "Telefon")]
  
        [RegularExpression(@"^0[0-9]{9}$", ErrorMessage = "Telefonul trebuie sa aiba 10 cifre si sa inceapa cu 0 ")]
        public string? Phone { get; set; }

        [Display(Name = "Nume Complet")]
        public string? FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }
        public ICollection<Adoption>? Adoptions { get; set; }
    }
}