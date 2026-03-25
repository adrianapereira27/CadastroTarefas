
using ToDoList.Domain.Enums;

namespace ToDoList.Domain.Entities
{
    public sealed class Tarefa  // sealed (não pode ser herdada)
    {
        public int Id { get; private set; }
        public string Titulo { get; private set; }
        public string Descricao { get; private set; }
        public StatusTarefa Status { get; private set; }
        public DateTime DataCriacao { get; private set; }

        protected Tarefa() { }  // só para o EF Core usar

        public Tarefa(string titulo, string descricao)
        {
            Validar(titulo, descricao);
            Titulo = titulo;
            Descricao = descricao;
            DataCriacao = DateTime.UtcNow;
            Status = StatusTarefa.Pendente;
        }

        public void AtualizarDados(string titulo, string descricao)
        {
            Validar(titulo, descricao);
            Titulo = titulo;
            Descricao = descricao;
        }

        public void AtualizarStatus(StatusTarefa novoStatus)
        {
            Status = novoStatus;
        }

        private void Validar(string titulo, string descricao)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("O título é obrigatório.");

            if (titulo.Length < 3)
                throw new ArgumentException("O título deve ter no mínimo 3 caracteres.");

            if (descricao?.Length > 200)
                throw new ArgumentException("A descrição deve ter no máximo 200 caracteres.");
        }
                
    }
}
