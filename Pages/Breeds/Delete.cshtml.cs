using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdapostAnimale.web.Data;
using AdapostAnimale.web.Models;

namespace AdapostAnimale.web.Pages.Breeds
{
    public class DeleteModel : PageModel
    {
        private readonly AdapostAnimale.web.Data.AdapostAnimalewebContext _context;

        public DeleteModel(AdapostAnimale.web.Data.AdapostAnimalewebContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Breed Breed { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var breed = await _context.Breed.FirstOrDefaultAsync(m => m.ID == id);

            if (breed == null)
            {
                return NotFound();
            }
            else
            {
                Breed = breed;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var breed = await _context.Breed.FindAsync(id);
            if (breed != null)
            {
                Breed = breed;
                _context.Breed.Remove(Breed);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
