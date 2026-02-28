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
    public class IndexModel : PageModel
    {
        private readonly RestrackDbContext.RestrackContext _context;

        public IndexModel(RestrackDbContext.RestrackContext context)
        {
            _context = context;
        }

        public IList<ResultType> ResultType { get;set; } = default!;

        public async Task OnGetAsync()
        {
            ResultType = await _context.ResultTypes.ToListAsync();
        }
    }
}
