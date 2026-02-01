using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GuestHouse_Dynamic.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Connection Logic
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Add Identity (Login Security)
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// 3. Add Razor Pages
builder.Services.AddRazorPages(options =>
{
    // This locks the entire "Admin" folder.
    // If you are not logged in, you cannot enter ANY page in this folder.
    options.Conventions.AuthorizeFolder("/Admin");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 4. Enable Authentication (Must be in this order!)
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();