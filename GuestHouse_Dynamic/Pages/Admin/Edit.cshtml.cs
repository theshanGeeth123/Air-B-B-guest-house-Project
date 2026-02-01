using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GuestHouse_Dynamic.Data;
using GuestHouse_Dynamic.Models;

namespace GuestHouse_Dynamic.Pages.Admin
{
    public class EditModel : PageModel
    {
        private readonly GuestHouse_Dynamic.Data.ApplicationDbContext _context;

        public EditModel(GuestHouse_Dynamic.Data.ApplicationDbContext context)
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

            var propertylisting =  await _context.Properties.FirstOrDefaultAsync(m => m.Id == id);
            if (propertylisting == null)
            {
                return NotFound();
            }
            PropertyListing = propertylisting;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(PropertyListing).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PropertyListingExists(PropertyListing.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool PropertyListingExists(int id)
        {
            return _context.Properties.Any(e => e.Id == id);
        }
    }
}
