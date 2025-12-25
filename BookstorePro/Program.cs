// Program.cs (IEmailSender xatosini hal qilgan + demo account ko‘rsatish uchun)
using BookstorePro.Data;
using BookstorePro.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// SQLite connection string
var connectionString = builder.Configuration.GetConnectionString("SQLiteConnection")
    ?? "Data Source=BookstorePro.db";

builder.Services.AddDbContext<BookstoreDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddHttpContextAccessor();

// IEmailSender ni fake (bo'sh) implementatsiya bilan registratsiya qilish
builder.Services.AddTransient<IEmailSender, FakeEmailSender>();

// Identity + Roles
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<BookstoreDbContext>()
.AddDefaultTokenProviders();

// Cookie settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.SlidingExpiration = true;
});

// MVC + Razor Pages
var mvcBuilder = builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

if (builder.Environment.IsDevelopment())
{
    mvcBuilder.AddRazorRuntimeCompilation();
}

var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// Seed Data + Demo account
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<BookstoreDbContext>();
        context.Database.Migrate();

        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // Rollarni yaratish
        string[] roles = { "Manager", "Customer" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Demo Manager account
        var managerEmail = "manager@bookstorepro.com";
        var managerUser = await userManager.FindByEmailAsync(managerEmail);
        if (managerUser == null)
        {
            managerUser = new AppUser
            {
                UserName = managerEmail,
                Email = managerEmail,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(managerUser, "Manager123!");
            await userManager.AddToRoleAsync(managerUser, "Manager");
        }

        // Demo Customer account
        var customerEmail = "customer@bookstorepro.com";
        var customerUser = await userManager.FindByEmailAsync(customerEmail);
        if (customerUser == null)
        {
            customerUser = new AppUser
            {
                UserName = customerEmail,
                Email = customerEmail,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(customerUser, "Customer123!");
            await userManager.AddToRoleAsync(customerUser, "Customer");
        }

        Console.WriteLine("Demo accounts created:");
        Console.WriteLine("Manager: manager@bookstorepro.com / Manager123!");
        Console.WriteLine("Customer: customer@bookstorepro.com / Customer123!");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

app.Run();

// Fake EmailSender – email jo‘natish kerak emasligi uchun
public class FakeEmailSender : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        // Hech narsa qilmaydi – faqat xatoni oldini oladi
        Console.WriteLine($"Fake email sent to {email}: {subject}");
        return Task.CompletedTask;
    }
}