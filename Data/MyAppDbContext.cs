using System;
using enterprise_incorporated_mvc_single_layer.Models;
using Microsoft.EntityFrameworkCore;

namespace enterprise_incorporated_mvc_single_layer.Data;

public class MyAppDbContext : DbContext
{
    public MyAppDbContext(DbContextOptions<MyAppDbContext> options) :base(options) { }

    public DbSet<Item> Items {get; set;}
}
