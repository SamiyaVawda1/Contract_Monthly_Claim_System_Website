using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CMCS_PartOne.Areas.Identity.Data;
using Microsoft.AspNetCore.Localization;
using System.Globalization;
using CMCS_PartOne.Models;
using CMCS_PartOne.Services;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("ApplicationDbContextConnection")
    ?? throw new InvalidOperationException("Connection string 'ApplicationDbContextConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

//this is for Identity -- adding ApplicationUser as a default identity and adding roles
//this ensures roles are added and stored in the database
builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();


//adding claim validation service so i can use it in my claim controller,
//basically to validate the claims before it is submitted
builder.Services.AddScoped<ClaimValidationService>();

//this is for the generation of invoice
builder.Services.AddScoped<InvoiceService>();


//enabling session for the application -- mainly for toastr notifications regarding claim status for users
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

app.UseSession();

//method to seed roles
async Task CreateRoles(IServiceProvider serviceProvider)
{
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    string[] roleNames = { "Admin", "User", "Manager", "Coordinator", "Lecturer" };

    foreach (var roleName in roleNames)
    {
        var roleExist = await roleManager.RoleExistsAsync(roleName);
        if (!roleExist)
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    //ensuring admin user exists
    var adminUser = await userManager.FindByEmailAsync("admin@gmail.com");
    if (adminUser == null)
    {
        var admin = new ApplicationUser
        {
            UserName = "admin@gmail.com",
            Email = "admin@gmail.com",
            FirstName = "Admin",
            LastName = "User",
            Department = "Admin",
            SignUpDate = DateTime.Now,
            EmailConfirmed = true  //setting email as confirmed when creating admin user
        };

        string adminPassword = "Admin123#";
        var createAdmin = await userManager.CreateAsync(admin, adminPassword);
        if (createAdmin.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
    else
    {
        //if the admin user already exists, manually set EmailConfirmed to true
        if (!adminUser.EmailConfirmed)
        {
            adminUser.EmailConfirmed = true;
            await userManager.UpdateAsync(adminUser);
        }
    }
}

//method to seed default claim policy
async Task SeedDefaultClaimPolicy(IServiceProvider serviceProvider)
{
    using var scope = serviceProvider.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!context.ClaimPolicy.Any())
    {
        var defaultPolicy = new ClaimPolicy
        {
            MaxHoursWorked = 744,
            MaxHourlyRate = 10000,
            MaxClaimDurationDays = 31
        };
        context.ClaimPolicy.Add(defaultPolicy);
        await context.SaveChangesAsync();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication(); 
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

//seeding roles, admin user and default claim policy
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await CreateRoles(services);
        await SeedDefaultClaimPolicy(services); //calling the seed policy method here
    }
    catch (Exception ex)
    {
        // Handle exception
        Console.WriteLine(ex.Message);
    }
}

//needed to change the culture from US to Europe because my decimals were using dots instead of commas which was causing 
//a claim form submission error
var supportedCultures = new[] { new CultureInfo("en-EU") };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-EU"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

app.Run();
