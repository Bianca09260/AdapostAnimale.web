using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdapostAnimale.web.Data;
using AdapostAnimale.web.Models;
using AdapostAnimale.web.Models.ViewModels; 

namespace AdapostAnimale.web.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly AdapostAnimale.web.Data.AdapostAnimalewebContext _context;

        public IndexModel(AdapostAnimale.web.Data.AdapostAnimalewebContext context)
        {
            _context = context;
        }

        public IList<Category> Category { get; set; } = default!;


        public CategoryIndexData CategoryData { get; set; }

  
        public int CategoryID { get; set; }

        public int AnimalID { get; set; }

        public async Task OnGetAsync(int? id, int? animalID)
        {
            CategoryData = new CategoryIndexData();

          
            CategoryData.Categories = await _context.Category
                .Include(i => i.Animals)
                    .ThenInclude(c => c.Breed) 
                .OrderBy(i => i.CategoryName)
                .ToListAsync();

           
            if (id != null)
            {
                CategoryID = id.Value;
                Category category = CategoryData.Categories
                    .Where(i => i.ID == id.Value).Single();

             
                CategoryData.Animals = category.Animals;
            }
        }
    }
}