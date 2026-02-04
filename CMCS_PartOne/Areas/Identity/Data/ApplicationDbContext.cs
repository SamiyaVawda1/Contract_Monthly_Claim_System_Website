using CMCS_PartOne.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CMCS_PartOne.Models; 

namespace CMCS_PartOne.Areas.Identity.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    //adding the Claim table to my database
    public DbSet<Claim> Claims { get; set; }

    public DbSet<Files> Files { get; set; }

    public DbSet<ContactRequests> ContactRequests { get; set; }

    public DbSet<ClaimPolicy> ClaimPolicy { get; set; }

    public DbSet<Invoice> Invoice { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
    }
}
