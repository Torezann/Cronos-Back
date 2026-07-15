using Cronos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cronos.Infrastructure.Persistence.Configurations;

public class StudySessionConfiguration : IEntityTypeConfiguration<StudySession>
{
    public void Configure(EntityTypeBuilder<StudySession> builder)
    {
        builder.ToTable("sessoes_estudo");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.UserId).HasColumnName("usuario_id").IsRequired();
        builder.Property(s => s.SubjectId).HasColumnName("materia_id").IsRequired();
        builder.Property(s => s.Date).HasColumnName("data").IsRequired();
        builder.Property(s => s.OriginalDate).HasColumnName("data_original");
        builder.Property(s => s.Time).HasColumnName("horario").IsRequired();
        builder.Property(s => s.DurationMinutes).HasColumnName("duracao_minutos").HasDefaultValue(60);
        builder.Property(s => s.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20);
        builder.Property(s => s.Note).HasColumnName("observacao").HasMaxLength(500).HasDefaultValue(string.Empty);
        builder.Property(s => s.CreatedAt).HasColumnName("criado_em");
        builder.Property(s => s.UpdatedAt).HasColumnName("atualizado_em");

        builder.HasIndex(s => s.UserId);
        builder.HasIndex(s => new { s.UserId, s.Date });
        builder.HasIndex(s => s.SubjectId);
    }
}
