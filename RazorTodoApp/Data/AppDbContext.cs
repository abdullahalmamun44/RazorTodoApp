using Microsoft.EntityFrameworkCore;
using RazorTodoApp.Models;

namespace RazorTodoApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TodoItems> TodoItems { get; set; }
        public DbSet<User> Users { get; set; }
    }
}