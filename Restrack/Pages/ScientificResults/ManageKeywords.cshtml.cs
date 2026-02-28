using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestrackDbContext;
using RestrackEntityLibrary.Entities;

namespace Restrack.Pages.ScientificResults;

public class ManageKeywordsModel : PageModel
{
    private readonly RestrackContext _context;

    public ManageKeywordsModel(RestrackContext context)
    {
        _context = context;
    }

    [BindProperty]
    public int ScientificResultId { get; set; }

    public string ScientificResultTitle { get; set; } = string.Empty;

    [BindProperty]
    public List<KeywordSelection> Keywords { get; set; } = new();

    public class KeywordSelection
    {
        public int KeywordId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var result = await _context.ScientificResults
            .Include(r => r.ScientificResultKeywords)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (result == null) return NotFound();

        ScientificResultId = result.Id;
        ScientificResultTitle = result.Title;

        var allKeywords = await _context.SearchKeywords
            .OrderBy(k => k.Name)
            .ToListAsync();

        var selectedIds = result.ScientificResultKeywords
            .Select(sk => sk.SearchKeywordId)
            .ToHashSet();

        Keywords = allKeywords.Select(k => new KeywordSelection
        {
            KeywordId = k.Id,
            Name = k.Name,
            IsSelected = selectedIds.Contains(k.Id)
        }).ToList();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var result = await _context.ScientificResults
            .Include(r => r.ScientificResultKeywords)
            .FirstOrDefaultAsync(r => r.Id == ScientificResultId);

        if (result == null) return NotFound();

        // ukloni stare veze
        _context.ScientificResultKeywords.RemoveRange(result.ScientificResultKeywords);

        // dodaj nove veze
        var selected = Keywords
            .Where(k => k.IsSelected)
            .Select(k => new ScientificResultKeyword
            {
                ScientificResultId = ScientificResultId,
                SearchKeywordId = k.KeywordId
            })
            .ToList();

        _context.ScientificResultKeywords.AddRange(selected);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}