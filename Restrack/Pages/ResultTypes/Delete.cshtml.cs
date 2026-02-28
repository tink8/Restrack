using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestrackDbContext;
using RestrackEntityLibrary.Entities;

namespace Restrack.Pages.ResultTypes
{
    public class DeleteModel : PageModel
    {
        private readonly RestrackDbContext.RestrackContext _context;

        public DeleteModel(RestrackDbContext.RestrackContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ResultType ResultType { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resulttype = await _context.ResultTypes.FirstOrDefaultAsync(m => m.Id == id);

            if (resulttype == null)
            {
                return NotFound();
            }
            else
            {
                ResultType = resulttype;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resulttype = await _context.ResultTypes.FindAsync(id);
            if (resulttype != null)
            {
                ResultType = resulttype;
                _context.ResultTypes.Remove(ResultType);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
