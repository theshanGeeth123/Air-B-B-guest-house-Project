using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GuestHouse_Dynamic.Data;
using GuestHouse_Dynamic.Models;

namespace GuestHouse_Dynamic.Pages.Admin
{
    public class DeleteModel : PageModel
    {
        private readonly GuestHouse_Dynamic.Data.ApplicationDbContext _context;

        public DeleteModel(GuestHouse_Dynamic.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PropertyListing PropertyListing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var propertylisting = await _context.Properties.FirstOrDefaultAsync(m => m.Id == id);

            if (propertylisting == null)
            {
                return NotFound();
            }
            else
            {
                PropertyListing = propertylisting;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var propertylisting = await _context.Properties.FindAsync(id);
            if (propertylisting != null)
            {
                PropertyListing = propertylisting;
                _context.Properties.Remove(PropertyListing);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
