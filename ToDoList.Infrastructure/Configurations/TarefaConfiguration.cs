using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoList.Domain.Entities;

namespace ToDoList.Infrastructure.Configurations
{
    class TarefaConfiguration : IEntityTypeConfiguration<Tarefa>
    {
        public void Configure(EntityTypeBuilder<Tarefa> builder)
        {
            // Nome da tabela no banco
            builder.ToTable("Tarefas");

            // Chave primária com auto incremento
            builder
                .HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            // Titulo: obrigatório, limite de caracteres
            builder.Property(e => e.Titulo)
                .IsRequired()
                .HasMaxLength(100);

            // Descricao: opcional, limite maior
            builder.Property(e => e.Descricao)
                .HasMaxLength(500);

            // Status: obrigatório, salva como string no banco (mais legível)
            builder.Property(e => e.Status)
                .IsRequired()
                .HasConversion<string>();

            // DataCriacao: obrigatório, valor padrão = agora
            builder.Property(e => e.DataCriacao)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        }
    }
}
