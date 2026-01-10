namespace AdapostAnimale.web.Models
{
    public class Breed
    {
        public int ID { get; set; }
        public string BreedName { get; set; }
        public ICollection<Animal>? Animals { get; set; }
    }
}
