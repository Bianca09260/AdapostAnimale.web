namespace AdapostAnimale.web.Models
{
    public class Trait
    {
        public int ID { get; set; }
        public string TraitName { get; set; } 
        public ICollection<AnimalTrait>? AnimalTraits { get; set; }
    }
}
