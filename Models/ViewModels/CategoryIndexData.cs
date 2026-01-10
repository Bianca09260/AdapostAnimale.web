using System.Security.Policy;
using AdapostAnimale.web.Models;

namespace AdapostAnimale.web.Models.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Animal> Animals { get; set; }
    }
}