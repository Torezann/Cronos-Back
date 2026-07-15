using Cronos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cronos.Infrastructure.Persistence.Configurations;

public class TemplateItemConfiguration : IEntityTypeConfiguration<TemplateItem>
{
    public void Configure(EntityTypeBuilder<TemplateItem> builder)
    {
        builder.ToTable("itens_cronograma");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.UserId).HasColumnName("usuario_id").IsRequired();
        builder.Property(t => t.SubjectId).HasColumnName("materia_id").IsRequired();
        builder.Property(t => t.DayOfWeek).HasColumnName("dia_semana").IsRequired();
        builder.Property(t => t.Time).HasColumnName("horario").IsRequired();
        builder.Property(t => t.DurationMinutes).HasColumnName("duracao_minutos").HasDefaultValue(60);
        builder.Property(t => t.CreatedAt).HasColumnName("criado_em");
        builder.Property(t => t.UpdatedAt).HasColumnName("atualizado_em");

        builder.HasIndex(t => t.UserId);
        builder.HasIndex(t => t.SubjectId);
    }
}
