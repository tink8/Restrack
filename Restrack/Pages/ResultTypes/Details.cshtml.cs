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
    public class DetailsModel : PageModel
    {
        private readonly RestrackDbContext.RestrackContext _context;

        public DetailsModel(RestrackDbContext.RestrackContext context)
        {
            _context = context;
        }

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
    }
}
