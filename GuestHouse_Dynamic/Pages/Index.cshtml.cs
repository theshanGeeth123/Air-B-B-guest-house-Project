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

        // This list will hold the rooms we fetch from the database
        public IList<PropertyListing> Rooms { get; set; } = default!;

        public async Task OnGetAsync()
        {
            // Go to the database and get all rooms
            Rooms = await _context.Properties.ToListAsync();
        }
    }
}