using Microsoft.EntityFrameworkCore;
using DayFlow.Models;

namespace DayFlow.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // This tells the database: "Please make a table for my TaskItems"
    public DbSet<TaskItem> TaskItems { get; set; }
}