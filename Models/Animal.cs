using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdapostAnimale.web.Models
{
    public class Animal
    {
        public int ID { get; set; }
        [Display(Name = "Nume Animal")]
        [Required(ErrorMessage = "Numele animalului este obligatoriu!")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Numele trebuie sa aiba intre 3 si 150 caractere.")]
        public string Name { get; set; }

        [Display(Name = "Varsta (Ani)")]
        [Column(TypeName = "decimal(6, 2)")]
        [Range(0.1, 30.0, ErrorMessage = "Varsta trebuie sa fie intre 0.1 si 30 ani")]
        public decimal Age { get; set; }

        [Display(Name = "Data Salvarii")]
        [DataType(DataType.Date)]
        public DateTime RescueDate { get; set; }

        [Display(Name = "Rasa")]
        public int? BreedID { get; set; }
        public Breed? Breed { get; set; }

        [Display(Name = "Categorie")]
        public int? CategoryID { get; set; }
        public Category? Category { get; set; }

        public ICollection<Adoption>? Adoptions { get; set; }
    }
}