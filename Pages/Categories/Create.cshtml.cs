using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AdapostAnimale.web.Data;
using AdapostAnimale.web.Models;

namespace AdapostAnimale.web.Pages.Categories
{
    public class CreateModel : PageModel
    {
        private readonly AdapostAnimale.web.Data.AdapostAnimalewebContext _context;

        public CreateModel(AdapostAnimale.web.Data.AdapostAnimalewebContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Category Category { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Category.Add(Category);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
