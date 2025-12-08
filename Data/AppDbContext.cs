using Microsoft.EntityFrameworkCore;
using MyApi.Models;
using EFCore.NamingConventions;
using MyApi.Data.Configurations;   // ← ОБЯЗАТЕЛЬНО!

namespace MyApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Spending> Spendings => Set<Spending>();
    public DbSet<Transaction> Transactions => Set<Transaction>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
           modelBuilder.ApplyConfiguration(new UserConfiguration());
    }
}
