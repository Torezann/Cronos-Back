namespace Cronos.Domain.Repositories;

/// <summary>
/// Coordinates a single transactional save across repositories (Unit of Work pattern),
/// keeping persistence concerns out of the Application layer.
/// </summary>
public interface IUnitOfWork
{
    IGoalRepository Goals { get; }

    ISubjectRepository Subjects { get; }

    ITemplateItemRepository TemplateItems { get; }

    IStudySessionRepository StudySessions { get; }

    IUserProfileRepository Profiles { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
