using ToDoList.Application.DTOs;

namespace ToDoList.Application.Interfaces
{
    public interface ITarefaService     // contrato do service
    {        
        Task<IEnumerable<TarefaResponseDto>> GetAllAsync();
        Task<TarefaResponseDto?> GetByIdAsync(int id);
        Task<TarefaResponseDto> CriarAsync(TarefaRequestDto dto);
        Task AtualizarAsync(int id, TarefaRequestDto dto);
        Task DeletarAsync(int id);
    }
}
