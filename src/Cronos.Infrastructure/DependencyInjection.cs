using Cronos.Application.Common;
using Cronos.Domain.Repositories;
using Cronos.Infrastructure.Auth;
using Cronos.Infrastructure.Persistence;
using Cronos.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cronos.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Wires EF Core against Supabase's managed PostgreSQL instance via Npgsql.
    /// The connection string is read from "ConnectionStrings:Supabase" — see appsettings and README
    /// for how to obtain it from the Supabase project dashboard (Project Settings → Database).
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Supabase")
            ?? throw new InvalidOperationException(
                "Connection string 'Supabase' não configurada. Defina ConnectionStrings:Supabase em appsettings, " +
                "variável de ambiente ou user-secrets.");

        services.AddDbContext<CronosDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.EnableRetryOnFailure(maxRetryCount: 3);
            }));

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.AddScoped<IGoalRepository, GoalRepository>();
        services.AddScoped<ISubjectRepository, SubjectRepository>();
        services.AddScoped<ITemplateItemRepository, TemplateItemRepository>();
        services.AddScoped<IStudySessionRepository, StudySessionRepository>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
