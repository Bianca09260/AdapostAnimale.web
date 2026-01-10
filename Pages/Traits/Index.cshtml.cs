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
    public class IndexModel : PageModel
    {
        private readonly AdapostAnimale.web.Data.AdapostAnimalewebContext _context;

        public IndexModel(AdapostAnimale.web.Data.AdapostAnimalewebContext context)
        {
            _context = context;
        }

        public IList<Trait> Trait { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Trait = await _context.Trait.ToListAsync();
        }
    }
}
