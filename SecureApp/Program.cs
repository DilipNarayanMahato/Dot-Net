using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SecureApp.Data;
using SecureApp.Filters;
using SecureApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.AddService<UnauthorizedLoggingFilter>(); // Logs unauthorized attempts
});
builder.Services.AddRazorPages();
builder.Services.AddScoped<UnauthorizedLoggingFilter>();

// Configure EF Core with SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=app.db"));

// Configure Identity
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    // Password policies
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 3;
    options.Lockout.AllowedForNewUsers = true;

    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configure cookie paths
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Authorization policies
builder.Services.AddAuthorization(options =>
{
    // Over22Only policy
    options.AddPolicy("Over22Only", policy =>
        policy.RequireAssertion(context =>
        {
            var dobClaim = context.User.FindFirst(c => c.Type == "DateOfBirth")?.Value;
            if (DateTime.TryParse(dobClaim, out var dob))
                return DateTime.Today.AddYears(-22) >= dob;
            return false;
        }));

    // Example: Department IT policy
    options.AddPolicy("DepartmentIT", policy =>
        policy.RequireClaim("Department", "IT"));
});

var app = builder.Build();

// Seed roles and users
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<AppUser>>();

    // Seed roles
    string[] roles = { "Admin", "User" };
    foreach (var role in roles)
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));

    // Seed Admin
    var adminEmail = "admin@example.com";
    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var admin = new AppUser
        {
            UserName = "admin",
            Email = adminEmail,
            DateOfBirth = new DateTime(1990, 1, 1)
        };
        await userManager.CreateAsync(admin, "Admin@1234!");
        await userManager.AddToRoleAsync(admin, "Admin");
        await userManager.AddClaimAsync(admin, new System.Security.Claims.Claim("Department", "IT"));
        await userManager.AddClaimAsync(admin, new System.Security.Claims.Claim("DateOfBirth", admin.DateOfBirth.ToString("yyyy-MM-dd")));
    }

    // Seed User
    var userEmail = "user@example.com";
    if (await userManager.FindByEmailAsync(userEmail) == null)
    {
        var user = new AppUser
        {
            UserName = "user",
            Email = userEmail,
            DateOfBirth = new DateTime(2005, 1, 1)
        };
        await userManager.CreateAsync(user, "User@1234!");
        await userManager.AddToRoleAsync(user, "User");
        await userManager.AddClaimAsync(user, new System.Security.Claims.Claim("Department", "HR"));
        await userManager.AddClaimAsync(user, new System.Security.Claims.Claim("DateOfBirth", user.DateOfBirth.ToString("yyyy-MM-dd")));
    }
}

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Default routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
