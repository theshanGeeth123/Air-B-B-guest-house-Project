using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GuestHouse_Dynamic.Data;
using GuestHouse_Dynamic.Models;

namespace GuestHouse_Dynamic.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. We allow this variable to be filled from the URL (e.g., ?SearchString=Bilbo)
        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        public IList<PropertyListing> Rooms { get; set; } = default!;

        public async Task OnGetAsync()
        {
            // 2. Start by selecting ALL rooms
            var query = _context.Properties.AsQueryable();

            // 3. If the user typed something, filter the list
            if (!string.IsNullOrEmpty(SearchString))
            {
                query = query.Where(s => s.Name.Contains(SearchString) || s.Description.Contains(SearchString));
            }

            // 4. Execute the query and get the results
            Rooms = await query.ToListAsync();
        }
    }
}