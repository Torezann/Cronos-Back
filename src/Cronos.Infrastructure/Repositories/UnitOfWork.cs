using Cronos.Domain.Repositories;
using Cronos.Infrastructure.Persistence;

namespace Cronos.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly CronosDbContext _context;

    public UnitOfWork(
        CronosDbContext context,
        IGoalRepository goals,
        ISubjectRepository subjects,
        ITemplateItemRepository templateItems,
        IStudySessionRepository studySessions,
        IUserProfileRepository profiles)
    {
        _context = context;
        Goals = goals;
        Subjects = subjects;
        TemplateItems = templateItems;
        StudySessions = studySessions;
        Profiles = profiles;
    }

    public IGoalRepository Goals { get; }

    public ISubjectRepository Subjects { get; }

    public ITemplateItemRepository TemplateItems { get; }

    public IStudySessionRepository StudySessions { get; }

    public IUserProfileRepository Profiles { get; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);
}
