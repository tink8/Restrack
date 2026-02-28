using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestrackDbContext;
using RestrackEntityLibrary.Entities;

namespace Restrack.Pages;

public class IndexModel : PageModel
{
    private readonly RestrackContext _context;

    public IndexModel(RestrackContext context)
    {
        _context = context;
    }

    public int ResultsCount { get; private set; }
    public int AuthorsCount { get; private set; }
    public int KeywordsCount { get; private set; }
    public int ReferencesCount { get; private set; }
    public int PublicationsCount { get; private set; }
    public int ResultTypesCount { get; private set; }

    public List<ScientificResult> LatestResults { get; private set; } = new();

    public async Task OnGetAsync()
    {
        ResultsCount = await _context.ScientificResults.CountAsync();
        AuthorsCount = await _context.Authors.CountAsync();
        KeywordsCount = await _context.SearchKeywords.CountAsync();
        ReferencesCount = await _context.ResultReferences.CountAsync();
        PublicationsCount = await _context.Publications.CountAsync();
        ResultTypesCount = await _context.ResultTypes.CountAsync();

        LatestResults = await _context.ScientificResults
            .Include(r => r.ResultType)
            .Include(r => r.Publication)
            .OrderByDescending(r => r.Id) // najnoviji unosi (jednostavno i radi)
            .Take(5)
            .ToListAsync();
    }
}