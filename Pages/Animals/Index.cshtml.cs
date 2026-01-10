using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdapostAnimale.web.Data;
using AdapostAnimale.web.Models;

namespace AdapostAnimale.web.Pages.Animals
{
    public class IndexModel : PageModel
    {
        private readonly AdapostAnimale.web.Data.AdapostAnimalewebContext _context;

        public IndexModel(AdapostAnimale.web.Data.AdapostAnimalewebContext context)
        {
            _context = context;
        }

        public IList<Animal> Animal { get; set; } = default!;

        public string NameSort { get; set; }
        public string BreedSort { get; set; }
        public string CurrentFilter { get; set; }

        public async Task OnGetAsync(string sortOrder, string searchString)
        {
         
            NameSort = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            BreedSort = sortOrder == "breed" ? "breed_desc" : "breed";

            CurrentFilter = searchString;

        
            IQueryable<Animal> animalsIQ = _context.Animal
                .Include(a => a.Breed)
                .Include(a => a.Category);
             

       
            if (!String.IsNullOrEmpty(searchString))
            {
                animalsIQ = animalsIQ.Where(s => s.Name.Contains(searchString)
                                       || s.Breed.BreedName.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    animalsIQ = animalsIQ.OrderByDescending(s => s.Name);
                    break;
                case "breed":
                    animalsIQ = animalsIQ.OrderBy(s => s.Breed.BreedName);
                    break;
                case "breed_desc":
                    animalsIQ = animalsIQ.OrderByDescending(s => s.Breed.BreedName);
                    break;
                default:
                    animalsIQ = animalsIQ.OrderBy(s => s.Name);
                    break;
            }

            Animal = await animalsIQ.AsNoTracking().ToListAsync();
        }
    }
}