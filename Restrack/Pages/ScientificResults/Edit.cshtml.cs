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

namespace Restrack.Pages.ScientificResults
{
    public class EditModel : PageModel
    {
        private readonly RestrackDbContext.RestrackContext _context;

        public EditModel(RestrackDbContext.RestrackContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ScientificResult ScientificResult { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var scientificresult =  await _context.ScientificResults.FirstOrDefaultAsync(m => m.Id == id);
            if (scientificresult == null)
            {
                return NotFound();
            }
            ScientificResult = scientificresult;
           ViewData["PublicationId"] = new SelectList(_context.Publications, "Id", "Name");
           ViewData["ResultTypeId"] = new SelectList(_context.ResultTypes, "Id", "Name");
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

            _context.Attach(ScientificResult).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ScientificResultExists(ScientificResult.Id))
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

        private bool ScientificResultExists(int id)
        {
            return _context.ScientificResults.Any(e => e.Id == id);
        }
    }
}
