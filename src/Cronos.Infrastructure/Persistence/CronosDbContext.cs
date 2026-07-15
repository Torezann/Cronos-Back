using System.Reflection;
using Cronos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cronos.Infrastructure.Persistence;

public class CronosDbContext(DbContextOptions<CronosDbContext> options) : DbContext(options)
{
    public DbSet<Goal> Goals => Set<Goal>();

    public DbSet<Subject> Subjects => Set<Subject>();

    public DbSet<TemplateItem> TemplateItems => Set<TemplateItem>();

    public DbSet<StudySession> StudySessions => Set<StudySession>();

    public DbSet<UserProfile> Profiles => Set<UserProfile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
