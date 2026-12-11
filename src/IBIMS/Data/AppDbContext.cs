namespace IBIMS.Data;

using System;
using IBIMS.Domain;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base (options) {}
    public AppDbContext() {}
    public DbSet<Department> Departments { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Item> Items { get; set; }
    public DbSet<Audit> Audits { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Picture> Pictures { get; set; }
    public DbSet<LoginAttempt> LoginAttempts { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;
        EnvReader.Load(".env");

        var host = Environment.GetEnvironmentVariable("IBIMS_DB_HOST");
        var port = Environment.GetEnvironmentVariable("IBIMS_DB_PORT");
        var username = Environment.GetEnvironmentVariable("IBIMS_DB_USER");
        var password = Environment.GetEnvironmentVariable("IBIMS_DB_PASSWORD");
        var database = Environment.GetEnvironmentVariable("IBIMS_DB_NAME");

        if (host == null || port == null || username == null || password == null || database == null)
        {
            Console.WriteLine("Database: Database connection could not be established because of missing environment variables");
            return;
        }

        optionsBuilder.UseMySQL(
            $"Server={host};Database={database};User={username};Password={password};Port={port};");

        Console.WriteLine("Database: Connection established");
    }
}