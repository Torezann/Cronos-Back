using Cronos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cronos.Infrastructure.Persistence.Configurations;

public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        builder.ToTable("materias");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.UserId).HasColumnName("usuario_id").IsRequired();
        builder.Property(s => s.GoalId).HasColumnName("meta_id").IsRequired();
        builder.Property(s => s.Name).HasColumnName("nome").HasMaxLength(120).IsRequired();
        builder.Property(s => s.ShortName).HasColumnName("nome_curto").HasMaxLength(40).IsRequired();
        builder.Property(s => s.Color).HasColumnName("cor").HasMaxLength(9).IsRequired();
        builder.Property(s => s.Weight).HasColumnName("peso").HasDefaultValue(3);
        builder.Property(s => s.QuestionsAnswered).HasColumnName("questoes_respondidas").HasDefaultValue(0);
        builder.Property(s => s.CreatedAt).HasColumnName("criado_em");
        builder.Property(s => s.UpdatedAt).HasColumnName("atualizado_em");

        builder.HasIndex(s => s.UserId);
        builder.HasIndex(s => s.GoalId);

        builder.HasMany(s => s.TemplateItems)
            .WithOne(t => t.Subject)
            .HasForeignKey(t => t.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.Sessions)
            .WithOne(t => t.Subject)
            .HasForeignKey(t => t.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
