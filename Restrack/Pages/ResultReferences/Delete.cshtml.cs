using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestrackDbContext;
using RestrackEntityLibrary.Entities;

namespace Restrack.Pages.ResultReferences
{
    public class DeleteModel : PageModel
    {
        private readonly RestrackDbContext.RestrackContext _context;

        public DeleteModel(RestrackDbContext.RestrackContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ResultReference ResultReference { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resultreference = await _context.ResultReferences.FirstOrDefaultAsync(m => m.Id == id);

            if (resultreference == null)
            {
                return NotFound();
            }
            else
            {
                ResultReference = resultreference;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resultreference = await _context.ResultReferences.FindAsync(id);
            if (resultreference != null)
            {
                ResultReference = resultreference;
                _context.ResultReferences.Remove(ResultReference);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
