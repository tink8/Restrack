using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestrackDbContext;
using RestrackEntityLibrary.Entities;

namespace Restrack.Pages.ScientificResults
{
    public class CreateModel : PageModel
    {
        private readonly RestrackContext _context;

        public CreateModel(RestrackContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ScientificResult ScientificResult { get; set; } = default!;

        public IActionResult OnGet()
        {
            LoadDropdowns();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Bitno: da dropdown ostane popunjen kada se forma vrati sa greškama
                LoadDropdowns();
                return Page();
            }

            _context.ScientificResults.Add(ScientificResult);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void LoadDropdowns()
        {
            ViewData["ResultTypeId"] = new SelectList(_context.ResultTypes, "Id", "Name");
            ViewData["PublicationId"] = new SelectList(_context.Publications, "Id", "Name");
        }
    }
}