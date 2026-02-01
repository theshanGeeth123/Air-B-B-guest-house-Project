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
    public class IndexModel : PageModel
    {
        private readonly GuestHouse_Dynamic.Data.ApplicationDbContext _context;

        public IndexModel(GuestHouse_Dynamic.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<PropertyListing> PropertyListing { get;set; } = default!;

        public async Task OnGetAsync()
        {
            PropertyListing = await _context.Properties.ToListAsync();
        }
    }
}
