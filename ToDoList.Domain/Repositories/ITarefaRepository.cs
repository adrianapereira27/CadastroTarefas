using ToDoList.Domain.Entities;

namespace ToDoList.Domain.Repositories
{
    public interface ITarefaRepository
    {
        Task<List<Tarefa>> GetAllAsync();
        Task<Tarefa> GetByIdAsync(int id);
        Task AddAsync(Tarefa tarefa);
        Task SaveChangesAsync();
        Task DeleteTarefaAsync(int id);
    }
}
