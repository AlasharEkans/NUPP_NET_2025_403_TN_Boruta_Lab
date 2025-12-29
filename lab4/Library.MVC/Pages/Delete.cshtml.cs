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
    public class DeleteModel : PageModel
    {
        private readonly lab3.Infrastructure.Lab3Context _context;

        public DeleteModel(lab3.Infrastructure.Lab3Context context)
        {
            _context = context;
        }

        [BindProperty]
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookmodel = await _context.Books.FindAsync(id);
            if (bookmodel != null)
            {
                BookModel = bookmodel;
                _context.Books.Remove(BookModel);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
