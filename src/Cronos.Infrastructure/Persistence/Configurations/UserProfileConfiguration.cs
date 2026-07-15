using Cronos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cronos.Infrastructure.Persistence.Configurations;

public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("perfis");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.UserId).HasColumnName("usuario_id").IsRequired();
        builder.Property(p => p.DisplayName).HasColumnName("nome_exibicao").HasMaxLength(80).IsRequired();
        builder.Property(p => p.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
        builder.Property(p => p.TimeZone).HasColumnName("fuso_horario").HasMaxLength(60).IsRequired();
        builder.Property(p => p.CreatedAt).HasColumnName("criado_em");
        builder.Property(p => p.UpdatedAt).HasColumnName("atualizado_em");

        builder.HasIndex(p => p.UserId).IsUnique();
    }
}
