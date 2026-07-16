using Microsoft.EntityFrameworkCore;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Repositories;

namespace ToDoList.Infrastructure.Repositories
{
    public class TarefaRepository : ITarefaRepository
    {
        private readonly ToDoListDbContext _dbContext;

        public TarefaRepository(ToDoListDbContext dbContext)
        {
            _dbContext = dbContext;
        }
           
        public async Task<IEnumerable<Tarefa>> GetAllAsync()
        {
            return await _dbContext.Tarefas.ToListAsync();
        }

        public async Task<Tarefa?> GetByIdAsync(int id)
        {
            return await _dbContext.Tarefas.SingleOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(Tarefa tarefa)
        {
            await _dbContext.Tarefas.AddAsync(tarefa);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Tarefa tarefa)
        {
            var existe = await _dbContext.Tarefas
                        .AnyAsync(t => t.Id == tarefa.Id);

            if (!existe)
                throw new KeyNotFoundException($"Tarefa {tarefa.Id} não encontrada.");

            _dbContext.Tarefas.Update(tarefa);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var tarefa = await _dbContext.Tarefas.SingleOrDefaultAsync(p => p.Id == id);

            if (tarefa is null)
                throw new KeyNotFoundException($"Tarefa {id} não encontrada.");

            _dbContext.Tarefas.Remove(tarefa);
            await _dbContext.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
