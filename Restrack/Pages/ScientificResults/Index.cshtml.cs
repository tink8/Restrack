using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestrackDbContext;
using RestrackEntityLibrary.Entities;

namespace Restrack.Pages.ScientificResults;

public class IndexModel : PageModel
{
    private readonly RestrackContext _context;

    public IndexModel(RestrackContext context)
    {
        _context = context;
    }

    public IList<ScientificResult> ScientificResult { get; set; } = new List<ScientificResult>();

    // Filteri (supports GET -> ostaju u URL-u)
    [BindProperty(SupportsGet = true)]
    public string? Title { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? YearFrom { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? YearTo { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? ResultTypeId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? AuthorId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? KeywordId { get; set; }

    // Dropdown liste
    public SelectList ResultTypes { get; set; } = default!;
    public SelectList Authors { get; set; } = default!;
    public SelectList Keywords { get; set; } = default!;

    public async Task OnGetAsync()
    {
        // Dropdown data
        ResultTypes = new SelectList(
            await _context.ResultTypes.OrderBy(x => x.Name).ToListAsync(),
            "Id",
            "Name",
            ResultTypeId
        );

        Authors = new SelectList(
            await _context.Authors
                .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName)
                .Select(a => new
                {
                    a.Id,
                    Name = a.LastName + " " + a.FirstName
                })
                .ToListAsync(),
            "Id",
            "Name",
            AuthorId
        );

        Keywords = new SelectList(
            await _context.SearchKeywords.OrderBy(k => k.Name).ToListAsync(),
            "Id",
            "Name",
            KeywordId
        );

        // Query
        var query = _context.ScientificResults
            .Include(r => r.ResultType)
            .Include(r => r.Publication)
            .Include(r => r.AuthorWorks).ThenInclude(aw => aw.Author)
            .Include(r => r.ScientificResultKeywords).ThenInclude(sk => sk.SearchKeyword)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Title))
        {
            query = query.Where(r => r.Title.Contains(Title));
        }

        if (YearFrom.HasValue)
        {
            query = query.Where(r => r.Year >= YearFrom.Value);
        }

        if (YearTo.HasValue)
        {
            query = query.Where(r => r.Year <= YearTo.Value);
        }

        if (ResultTypeId.HasValue)
        {
            query = query.Where(r => r.ResultTypeId == ResultTypeId.Value);
        }

        if (AuthorId.HasValue)
        {
            query = query.Where(r => r.AuthorWorks.Any(aw => aw.AuthorId == AuthorId.Value));
        }

        if (KeywordId.HasValue)
        {
            query = query.Where(r => r.ScientificResultKeywords.Any(sk => sk.SearchKeywordId == KeywordId.Value));
        }

        ScientificResult = await query
            .OrderByDescending(r => r.Year)
            .ThenBy(r => r.Title)
            .ToListAsync();
    }
}