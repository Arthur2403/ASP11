using ContactsHtmxApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactsHtmxApp.Data;

public sealed class ContactDbContext : DbContext
{
    public ContactDbContext(DbContextOptions<ContactDbContext> options) : base(options)
    {
    }

    public DbSet<Contact> Contacts => Set<Contact>();
}