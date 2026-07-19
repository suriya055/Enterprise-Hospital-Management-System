using Microsoft.Extensions.DependencyInjection;

namespace Hospital.Jobs;

public static class DependencyInjection
{
    public static IServiceCollection AddJobFoundation(this IServiceCollection services)
    {
        return services;
    }
}
