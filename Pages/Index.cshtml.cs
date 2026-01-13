using AdapostAnimale.web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AdapostAnimale.web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly AdapostAnimale.web.Data.AdapostAnimalewebContext _context;

        public IndexModel(ILogger<IndexModel> logger, AdapostAnimale.web.Data.AdapostAnimalewebContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IList<Adoption> Adoptions { get; set; } = default!;

        public async Task OnGetAsync()
        {
            // Initializam lista ca fiind goala pentru inceput
            Adoptions = new List<Adoption>();

            // 1. Verificam daca utilizatorul este logat
            if (User.Identity.IsAuthenticated)
            {
                // Luam email-ul utilizatorului curent
                string userEmail = User.Identity.Name;

                if (_context.Adoption != null)
                {
                    // 2. Aducem DOAR adoptiile unde Membrul are email-ul utilizatorului logat
                    Adoptions = await _context.Adoption
                        .Include(a => a.Animal)
                        .Include(m => m.Member)
                        .Where(x => x.Member.Email == userEmail) // <--- FILTRAREA MAGICA
                        .OrderByDescending(x => x.AdoptionDate)
                        .ToListAsync();
                }
            }
        }
    }
}