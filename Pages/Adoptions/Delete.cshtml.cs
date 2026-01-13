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
    public class DeleteModel : PageModel
    {
        private readonly AdapostAnimale.web.Data.AdapostAnimalewebContext _context;

        public DeleteModel(AdapostAnimale.web.Data.AdapostAnimalewebContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Adoption Adoption { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

          
            Adoption = await _context.Adoption
                .Include(a => a.Animal).ThenInclude(b => b.Breed) 
                .Include(a => a.Member)                           
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Adoption == null)
            {
                return NotFound();
            }

          

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

         
            var adoption = await _context.Adoption.FindAsync(id);

            if (adoption != null)
            {
                Adoption = adoption;
                _context.Adoption.Remove(Adoption);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}