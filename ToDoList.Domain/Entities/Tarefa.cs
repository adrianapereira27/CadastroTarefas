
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

        public Tarefa(string titulo, string descricao)
        {
            Validar(titulo);
            Titulo = titulo;
            Descricao = descricao;
            DataCriacao = DateTime.UtcNow;
            Status = StatusTarefa.Pendente;
        }

        private void Validar(string Titulo)
        {
            if (Titulo.Length < 3)
                throw new ArgumentException("O título deve ter no mínimo 3 caracteres");
        }

        
    }
}
