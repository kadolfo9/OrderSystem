using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OrderSystem.Models;
using StackExchange.Redis;

namespace OrderSystem.Context;

public class AppDatabaseContext(DbContextOptions<AppDatabaseContext> options) : IdentityDbContext<User>(options)
{
    // public DbSet<Order> Orders { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
}