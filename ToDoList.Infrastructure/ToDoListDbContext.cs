using Microsoft.EntityFrameworkCore;
using ToDoList.Domain.Entities;
using System.Reflection;


namespace ToDoList.Infrastructure
{
    public class ToDoListDbContext : DbContext
    {
        // construtor
        public ToDoListDbContext(DbContextOptions<ToDoListDbContext> options) : base(options)
        {
        }

        public DbSet<Tarefa> Tarefas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }
    }
}
