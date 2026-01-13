using Microsoft.AspNetCore.Authorization;
using AdapostAnimale.web.Data;
using AdapostAnimale.web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace AdapostAnimale.web.Pages.Adoptions
   
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly AdapostAnimale.web.Data.AdapostAnimalewebContext _context;

        public IndexModel(AdapostAnimale.web.Data.AdapostAnimalewebContext context)
        {
            _context = context;
        }

        public IList<Adoption> Adoption { get;set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Adoption != null)
            {
                Adoption = await _context.Adoption
                    .Include(a => a.Animal)
                        .ThenInclude(a => a.Breed) 
                    .Include(a => a.Member)
                    .ToListAsync();
            }
        }
    }
}
