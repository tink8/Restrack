using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestrackDbContext;
using RestrackEntityLibrary.Entities;

namespace Restrack.Pages.SearchKeywords
{
    public class DetailsModel : PageModel
    {
        private readonly RestrackDbContext.RestrackContext _context;

        public DetailsModel(RestrackDbContext.RestrackContext context)
        {
            _context = context;
        }

        public SearchKeyword SearchKeyword { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var searchkeyword = await _context.SearchKeywords.FirstOrDefaultAsync(m => m.Id == id);
            if (searchkeyword == null)
            {
                return NotFound();
            }
            else
            {
                SearchKeyword = searchkeyword;
            }
            return Page();
        }
    }
}
