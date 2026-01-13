using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdapostAnimale.web.Data;
using AdapostAnimale.web.Models;

namespace AdapostAnimale.web.Pages.Traits
{
    public class DeleteModel : PageModel
    {
        private readonly AdapostAnimale.web.Data.AdapostAnimalewebContext _context;

        public DeleteModel(AdapostAnimale.web.Data.AdapostAnimalewebContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Trait Trait { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trait = await _context.Trait.FirstOrDefaultAsync(m => m.ID == id);

            if (trait == null)
            {
                return NotFound();
            }
            else
            {
                Trait = trait;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trait = await _context.Trait.FindAsync(id);
            if (trait != null)
            {
                Trait = trait;
                _context.Trait.Remove(Trait);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
