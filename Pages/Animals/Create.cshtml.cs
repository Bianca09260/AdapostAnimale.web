using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AdapostAnimale.web.Data;
using AdapostAnimale.web.Models;
using Microsoft.AspNetCore.Authorization; 

namespace AdapostAnimale.web.Pages.Animals
{
    
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly AdapostAnimale.web.Data.AdapostAnimalewebContext _context;

        public CreateModel(AdapostAnimale.web.Data.AdapostAnimalewebContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
          
            ViewData["BreedID"] = new SelectList(_context.Breed, "ID", "BreedName");
            ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "CategoryName");
            return Page();
        }

        [BindProperty]
        public Animal Animal { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
             
                ViewData["BreedID"] = new SelectList(_context.Breed, "ID", "BreedName");
                ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "CategoryName");
                return Page();
            }

            _context.Animal.Add(Animal);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}