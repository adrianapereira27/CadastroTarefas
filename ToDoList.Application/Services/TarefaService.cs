using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Repositories;

namespace ToDoList.Application.Services
{
    public class TarefaService : ITarefaService    
    {
        private readonly ITarefaRepository _repository;

        public TarefaService(ITarefaRepository repository)
        {
            _repository = repository;
        }

        public async Task AtualizarAsync(int id, TarefaRequestDto dto)
        {
            var tarefa = await _repository.GetByIdAsync(id);

            if (tarefa is null)
                throw new KeyNotFoundException($"Tarefa {id} não encontrada.");

            tarefa.AtualizarDados(dto.Titulo, dto.Descricao);

            await _repository.UpdateAsync(tarefa);
        }

        public async Task<TarefaResponseDto> CriarAsync(TarefaRequestDto dto)
        {
            var tarefa = new Tarefa(dto.Titulo, dto.Descricao);

            await _repository.AddAsync(tarefa);

            return ToResponseDto(tarefa);
        }

        public async Task DeletarAsync(int id)
        {
            var tarefa = await _repository.GetByIdAsync(id);

            if (tarefa is null)
                throw new KeyNotFoundException($"Tarefa {id} não encontrada.");

            await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<TarefaResponseDto>> GetAllAsync()
        {
            var tarefas = await _repository.GetAllAsync();

            return tarefas.Select(t => ToResponseDto(t));
        }

        public async Task<TarefaResponseDto?> GetByIdAsync(int id)
        {
            var tarefa = await _repository.GetByIdAsync(id);

            if (tarefa is null)
                return null;

            return ToResponseDto(tarefa);
        }

        // Método privado para não repetir o mapeamento em todo lugar
        private TarefaResponseDto ToResponseDto(Tarefa tarefa) => new()
        {
            Id = tarefa.Id,
            Titulo = tarefa.Titulo,
            Descricao = tarefa.Descricao,
            Status = tarefa.Status.ToString(),
            DataCriacao = tarefa.DataCriacao
        };
    }
}
