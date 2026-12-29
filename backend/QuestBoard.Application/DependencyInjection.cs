using Microsoft.Extensions.DependencyInjection;

namespace QuestBoard.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register CQRS command/query handlers here as features are implemented
        return services;
    }
}
