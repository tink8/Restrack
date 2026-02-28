using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestrackDbContext;
using RestrackEntityLibrary.Entities;

namespace Restrack.Pages.ScientificResults
{
    public class DetailsModel : PageModel
    {
        private readonly RestrackDbContext.RestrackContext _context;

        public DetailsModel(RestrackDbContext.RestrackContext context)
        {
            _context = context;
        }

        public ScientificResult ScientificResult { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var scientificresult = await _context.ScientificResults.FirstOrDefaultAsync(m => m.Id == id);
            if (scientificresult == null)
            {
                return NotFound();
            }
            else
            {
                ScientificResult = scientificresult;
            }
            return Page();
        }
    }
}
