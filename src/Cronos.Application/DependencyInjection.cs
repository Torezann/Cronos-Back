using Cronos.Application.Interfaces;
using Cronos.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Cronos.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);

        services.AddScoped<IGoalService, GoalService>();
        services.AddScoped<ISubjectService, SubjectService>();
        services.AddScoped<ITemplateItemService, TemplateItemService>();
        services.AddScoped<IStudySessionService, StudySessionService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IProfileService, ProfileService>();

        return services;
    }
}
