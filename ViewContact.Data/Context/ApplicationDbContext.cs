using Microsoft.EntityFrameworkCore;
using ViewContact.DataAccess.Entities;

namespace ViewContact.DataAccess.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<AdminUser> AdminUser { get; set; } = null!;

    public DbSet<Contact> Contacts { get; set; } = null!;
}