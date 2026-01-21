using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Szekely_Izolda_Lab2.Data;
using Szekely_Izolda_Lab2.Models;

namespace Szekely_Izolda_Lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Szekely_Izolda_Lab2.Data.Szekely_Izolda_Lab2Context _context;

        public CreateModel(Szekely_Izolda_Lab2.Data.Szekely_Izolda_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
