using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdapostAnimale.web.Data;
using AdapostAnimale.web.Models;

namespace AdapostAnimale.web.Pages.Adoptions
{
    public class DetailsModel : PageModel
    {
        private readonly AdapostAnimale.web.Data.AdapostAnimalewebContext _context;

        public DetailsModel(AdapostAnimale.web.Data.AdapostAnimalewebContext context)
        {
            _context = context;
        }

        public Adoption Adoption { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adoption = await _context.Adoption.FirstOrDefaultAsync(m => m.ID == id);
            Adoption = await _context.Adoption
        .Include(a => a.Animal).ThenInclude(b => b.Breed)
        .Include(a => a.Member)
        .FirstOrDefaultAsync(m => m.ID == id);
            if (adoption == null)
            {
                return NotFound();
            }
            else
            {
                Adoption = adoption;
            }
            return Page();
        }
    }
}
