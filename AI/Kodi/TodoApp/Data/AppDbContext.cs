using Microsoft.EntityFrameworkCore;
using TodoApp.Models;

namespace TodoApp.Data;

// DbContext = "ura" mes kodit C# dhe bazës së të dhënave (këtu SQLite, një skedar todo.db).
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TodoItem> Todos => Set<TodoItem>();
}
