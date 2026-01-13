namespace AdapostAnimale.web.Models
{
    public class Category
    {
        public int ID { get; set; }
        public string CategoryName { get; set; }
        public ICollection<Animal>? Animals { get; set; }
    }
}
