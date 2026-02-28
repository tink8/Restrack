using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestrackDbContext;
using RestrackEntityLibrary.Entities;

namespace Restrack.Pages.ScientificResults;

public class ManageReferencesModel : PageModel
{
    private readonly RestrackContext _context;

    public ManageReferencesModel(RestrackContext context)
    {
        _context = context;
    }

    [BindProperty]
    public int ScientificResultId { get; set; }

    public string ScientificResultTitle { get; set; } = string.Empty;

    [BindProperty]
    public List<ReferenceSelection> References { get; set; } = new();

    public class ReferenceSelection
    {
        public int ReferenceId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int? Year { get; set; }
        public string Type { get; set; } = string.Empty;

        public bool IsSelected { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var result = await _context.ScientificResults
            .Include(r => r.ScientificResultReferences)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (result == null) return NotFound();

        ScientificResultId = result.Id;
        ScientificResultTitle = result.Title;

        var allReferences = await _context.ResultReferences
            .OrderBy(r => r.Title)
            .ToListAsync();

        var selectedIds = result.ScientificResultReferences
            .Select(sr => sr.ResultReferenceId)
            .ToHashSet();

        References = allReferences.Select(r => new ReferenceSelection
        {
            ReferenceId = r.Id,
            Title = r.Title,
            Year = r.Year,
            Type = r.Type,
            IsSelected = selectedIds.Contains(r.Id)
        }).ToList();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var result = await _context.ScientificResults
            .Include(r => r.ScientificResultReferences)
            .FirstOrDefaultAsync(r => r.Id == ScientificResultId);

        if (result == null) return NotFound();

        _context.ScientificResultReferences.RemoveRange(result.ScientificResultReferences);

        var selected = References
            .Where(r => r.IsSelected)
            .Select(r => new ScientificResultReference
            {
                ScientificResultId = ScientificResultId,
                ResultReferenceId = r.ReferenceId
            })
            .ToList();

        _context.ScientificResultReferences.AddRange(selected);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}