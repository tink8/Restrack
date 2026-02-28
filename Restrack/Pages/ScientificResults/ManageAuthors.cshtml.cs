using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestrackDbContext;
using RestrackEntityLibrary.Entities;

namespace Restrack.Pages.ScientificResults;

public class ManageAuthorsModel : PageModel
{
    private readonly RestrackContext _context;

    public ManageAuthorsModel(RestrackContext context)
    {
        _context = context;
    }

    [BindProperty]
    public int ScientificResultId { get; set; }

    public string ScientificResultTitle { get; set; } = string.Empty;

    [BindProperty]
    public List<AuthorSelection> Authors { get; set; } = new();

    public class AuthorSelection
    {
        public int AuthorId { get; set; }
        public string DisplayName { get; set; } = string.Empty;

        public bool IsSelected { get; set; }

        public int AuthorOrder { get; set; } = 1;
        public string? Role { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var result = await _context.ScientificResults
            .Include(r => r.AuthorWorks)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (result == null) return NotFound();

        ScientificResultId = result.Id;
        ScientificResultTitle = result.Title;

        var allAuthors = await _context.Authors
            .OrderBy(a => a.LastName)
            .ThenBy(a => a.FirstName)
            .ToListAsync();

        var existing = result.AuthorWorks.ToDictionary(x => x.AuthorId, x => x);

        Authors = allAuthors.Select(a =>
        {
            var display = $"{a.LastName} {a.FirstName} ({a.Email})";
            if (existing.TryGetValue(a.Id, out var aw))
            {
                return new AuthorSelection
                {
                    AuthorId = a.Id,
                    DisplayName = display,
                    IsSelected = true,
                    AuthorOrder = aw.AuthorOrder,
                    Role = aw.Role
                };
            }

            return new AuthorSelection
            {
                AuthorId = a.Id,
                DisplayName = display,
                IsSelected = false,
                AuthorOrder = 1,
                Role = null
            };
        }).ToList();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var result = await _context.ScientificResults
            .Include(r => r.AuthorWorks)
            .FirstOrDefaultAsync(r => r.Id == ScientificResultId);

        if (result == null) return NotFound();

        // obriši postojeæe veze
        _context.AuthorWorks.RemoveRange(result.AuthorWorks);

        // dodaj nove selektovane
        var selected = Authors
            .Where(a => a.IsSelected)
            .Select(a => new AuthorWork
            {
                ScientificResultId = ScientificResultId,
                AuthorId = a.AuthorId,
                AuthorOrder = a.AuthorOrder <= 0 ? 1 : a.AuthorOrder,
                Role = string.IsNullOrWhiteSpace(a.Role) ? null : a.Role.Trim()
            })
            .ToList();

        _context.AuthorWorks.AddRange(selected);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}