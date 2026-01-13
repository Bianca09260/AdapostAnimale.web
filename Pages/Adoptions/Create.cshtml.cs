using AdapostAnimale.web.Data;
using AdapostAnimale.web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Threading.Tasks;

namespace AdapostAnimale.web.Pages.Adoptions
{
    [Authorize] 
    public class CreateModel : PageModel
    {
        private readonly AdapostAnimale.web.Data.AdapostAnimalewebContext _context;

        public CreateModel(AdapostAnimale.web.Data.AdapostAnimalewebContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Adoption Adoption { get; set; } = default!;

        public SelectList CategoryList { get; set; }

        public IActionResult OnGet()
        {
            CategoryList = new SelectList(_context.Category, "ID", "CategoryName");
            return Page();
        }
        public JsonResult OnGetBreeds(int categoryId)
        {
            var breeds = _context.Animal
                .Where(a => a.CategoryID == categoryId)
                .Select(a => a.Breed)
                .Distinct()
                .Select(b => new { id = b.ID, name = b.BreedName })
                .ToList();

            return new JsonResult(breeds);
        }
        public JsonResult OnGetAnimals(int categoryId, int breedId)
        {
            var animals = _context.Animal
                .Where(a => a.CategoryID == categoryId && a.BreedID == breedId)
                .Select(a => new { id = a.ID, name = a.Name })
                .ToList();

            return new JsonResult(animals);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userEmail = User.Identity.Name;
            var member = await _context.Member.FirstOrDefaultAsync(m => m.Email == userEmail);

            if (member == null)
            {
                ModelState.AddModelError(string.Empty, "Nu s-a găsit un profil de membru pentru acest cont.");
                CategoryList = new SelectList(_context.Category, "ID", "CategoryName");
                return Page();
            }

            Adoption.MemberID = member.ID;

            if (Adoption.AnimalID == 0 || Adoption.AdoptionDate == default)
            {
                CategoryList = new SelectList(_context.Category, "ID", "CategoryName");
                return Page();
            }

            _context.Adoption.Add(Adoption);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}