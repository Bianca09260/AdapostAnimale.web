using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AdapostAnimale.web.Data;
using AdapostAnimale.web.Models;

namespace AdapostAnimale.web.Pages.Adoptions
{
    public class EditModel : PageModel
    {
        private readonly AdapostAnimale.web.Data.AdapostAnimalewebContext _context;

        public EditModel(AdapostAnimale.web.Data.AdapostAnimalewebContext context)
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

            var adoption =  await _context.Adoption.FirstOrDefaultAsync(m => m.ID == id);
            if (adoption == null)
            {
                return NotFound();
            }
            var animalList = _context.Animal.Include(b => b.Breed).Select(x => new
            {
                x.ID,
                AnimalFullName = x.Name + " (" + x.Breed.BreedName + ")"
            });

            Adoption = adoption;
           ViewData["AnimalID"] = new SelectList(_context.Animal, "ID", "ID");
           ViewData["MemberID"] = new SelectList(_context.Member, "ID", "ID");
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Adoption).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AdoptionExists(Adoption.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool AdoptionExists(int id)
        {
            return _context.Adoption.Any(e => e.ID == id);
        }
    }
}
