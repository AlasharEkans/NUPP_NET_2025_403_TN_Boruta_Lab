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
    public class DetailsModel : PageModel
    {
        private readonly lab3.Infrastructure.Lab3Context _context;

        public DetailsModel(lab3.Infrastructure.Lab3Context context)
        {
            _context = context;
        }

        public BookModel BookModel { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookmodel = await _context.Books.FirstOrDefaultAsync(m => m.Id == id);

            if (bookmodel is not null)
            {
                BookModel = bookmodel;

                return Page();
            }

            return NotFound();
        }
    }
}
