using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using lab3.Infrastructure;
using lab3.Infrastructure.Models;

namespace Library.MVC.Pages
{
    public class IndexModel : PageModel
    {
        private readonly lab3.Infrastructure.Lab3Context _context;

        public IndexModel(lab3.Infrastructure.Lab3Context context)
        {
            _context = context;
        }

        public IList<BookModel> BookModel { get;set; } = default!;

        public async Task OnGetAsync()
        {
            BookModel = await _context.Books.ToListAsync();
        }
    }
}
