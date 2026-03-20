using Microsoft.EntityFrameworkCore;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Repositories;

namespace ToDoList.Infrastructure.Repositories
{
    class TarefaRepository : ITarefaRepository
    {
        private readonly ToDoListDbContext _dbContext;

        public TarefaRepository(ToDoListDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(Tarefa tarefa)
        {
            await _dbContext.Tarefas.AddAsync(tarefa);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteTarefaAsync(int id)
        {
            var tarefa = await _dbContext.Tarefas.SingleOrDefaultAsync(p => p.Id == id);

            _dbContext.Tarefas.Remove(tarefa);
            _dbContext.SaveChanges();
        }

        public async Task<List<Tarefa>> GetAllAsync()
        {
            return await _dbContext.Tarefas.ToListAsync();
        }

        public async Task<Tarefa> GetByIdAsync(int id)
        {
            return await _dbContext.Tarefas.SingleOrDefaultAsync(p => p.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
