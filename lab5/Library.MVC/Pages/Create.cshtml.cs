using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using lab3.Infrastructure;
using lab3.Infrastructure.Models;

namespace Library.MVC.Pages
{
    public class CreateModel : PageModel
    {
        private readonly lab3.Infrastructure.Lab3Context _context;

        public CreateModel(lab3.Infrastructure.Lab3Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public BookModel BookModel { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Books.Add(BookModel);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
