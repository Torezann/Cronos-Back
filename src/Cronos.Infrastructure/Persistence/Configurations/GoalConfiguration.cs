using Cronos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cronos.Infrastructure.Persistence.Configurations;

public class GoalConfiguration : IEntityTypeConfiguration<Goal>
{
    public void Configure(EntityTypeBuilder<Goal> builder)
    {
        builder.ToTable("metas");

        builder.HasKey(g => g.Id);
        builder.Property(g => g.Id).HasColumnName("id");
        builder.Property(g => g.UserId).HasColumnName("usuario_id").IsRequired();
        builder.Property(g => g.Name).HasColumnName("nome").HasMaxLength(120).IsRequired();
        builder.Property(g => g.Description).HasColumnName("descricao").HasMaxLength(500);
        builder.Property(g => g.TargetDate).HasColumnName("data_meta");
        builder.Property(g => g.IsPinned).HasColumnName("fixada").HasDefaultValue(false);
        builder.Property(g => g.CreatedAt).HasColumnName("criado_em");
        builder.Property(g => g.UpdatedAt).HasColumnName("atualizado_em");

        builder.HasIndex(g => g.UserId);

        builder.HasMany(g => g.Subjects)
            .WithOne(s => s.Goal)
            .HasForeignKey(s => s.GoalId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
