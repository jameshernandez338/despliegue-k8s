using Despliegue.Application.Interfaces;
using Despliegue.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Despliegue.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IKubernetesService, KubernetesService>();
        services.AddSingleton<IArgoCdService, ArgoCdService>();
        services.AddSingleton<IHelmService, HelmService>();
        return services;
    }
}
