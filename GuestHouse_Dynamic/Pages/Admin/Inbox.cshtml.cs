using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GuestHouse_Dynamic.Data;
using GuestHouse_Dynamic.Models;
using Microsoft.AspNetCore.Authorization;

namespace GuestHouse_Dynamic.Pages.Admin
{
    [Authorize] // Protects this page so only logged-in Admins see it
    public class InboxModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public InboxModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<GuestMessage> Messages { get; set; } = default!;

        public async Task OnGetAsync()
        {
            // Get messages from database, newest first
            Messages = await _context.GuestMessages
                .OrderByDescending(m => m.DateSent)
                .ToListAsync();
        }
    }
}