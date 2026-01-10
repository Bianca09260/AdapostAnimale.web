using System.ComponentModel.DataAnnotations;

namespace AdapostAnimale.web.Models
{
    public class Adoption
    {
        public int ID { get; set; }

        public int? MemberID { get; set; }
        public Member? Member { get; set; }

        public int? AnimalID { get; set; } 
        public Animal? Animal { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data Adopției")]
        public DateTime AdoptionDate { get; set; } 
    }
}