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

namespace Restrack.Pages.ResultTypes
{
    public class EditModel : PageModel
    {
        private readonly RestrackDbContext.RestrackContext _context;

        public EditModel(RestrackDbContext.RestrackContext context)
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

            var resulttype =  await _context.ResultTypes.FirstOrDefaultAsync(m => m.Id == id);
            if (resulttype == null)
            {
                return NotFound();
            }
            ResultType = resulttype;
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

            _context.Attach(ResultType).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ResultTypeExists(ResultType.Id))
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

        private bool ResultTypeExists(int id)
        {
            return _context.ResultTypes.Any(e => e.Id == id);
        }
    }
}
