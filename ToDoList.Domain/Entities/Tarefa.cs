
namespace ToDoList.Domain.Entities
{
    public sealed class Tarefa  // sealed (não pode ser herdada)
    {
        public int Id { get; private set; }

        public string Titulo { get; private set; }

        public string Descricao { get; private set; }

        public DateTime? DataLimite { get; private set; }

        public bool Concluida { get; private set; }

        public Tarefa(string titulo, string descricao, DateTime? dataLimite, bool concluida)
        {
            Validar(titulo);
            Titulo = titulo;
            Descricao = descricao;
            DataLimite = dataLimite;
            Concluida = concluida;
        }

        private void Validar(string Titulo)
        {
            if (Titulo.Length < 3)
                throw new ArgumentException("O título deve ter no mínimo 3 caracteres");
        }

        
    }
}
