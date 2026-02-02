using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GuestHouse_Dynamic.Data;
using GuestHouse_Dynamic.Models;

namespace GuestHouse_Dynamic.Pages
{
    public class ContactModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ContactModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // This links the Form fields to our Code
        [BindProperty]
        public GuestMessage Message { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Save to Database
            _context.GuestMessages.Add(Message);
            await _context.SaveChangesAsync();

            // Success Message
            TempData["Success"] = "Thank you! We have received your message.";

            // CHANGE: Redirect to the Home Page instead of staying here
            return RedirectToPage("/Index");
        }
    }
}