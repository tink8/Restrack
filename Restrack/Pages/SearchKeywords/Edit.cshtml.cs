using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestrackDbContext;
using RestrackEntityLibrary.Entities;

namespace Restrack.Pages.SearchKeywords
{
    public class EditModel : PageModel
    {
        private readonly RestrackDbContext.RestrackContext _context;

        public EditModel(RestrackDbContext.RestrackContext context)
        {
            _context = context;
        }

        [BindProperty]
        public SearchKeyword SearchKeyword { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var searchkeyword =  await _context.SearchKeywords.FirstOrDefaultAsync(m => m.Id == id);
            if (searchkeyword == null)
            {
                return NotFound();
            }
            SearchKeyword = searchkeyword;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(SearchKeyword).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SearchKeywordExists(SearchKeyword.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool SearchKeywordExists(int id)
        {
            return _context.SearchKeywords.Any(e => e.Id == id);
        }
    }
}
