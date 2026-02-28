using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestrackDbContext;
using RestrackEntityLibrary.Entities;

namespace Restrack.Pages.SearchKeywords
{
    public class CreateModel : PageModel
    {
        private readonly RestrackDbContext.RestrackContext _context;

        public CreateModel(RestrackDbContext.RestrackContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public SearchKeyword SearchKeyword { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.SearchKeywords.Add(SearchKeyword);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
