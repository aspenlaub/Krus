using Aspenlaub.Net.GitHub.CSharp.Krus.Interfaces;
using Autofac;
using Microsoft.Extensions.DependencyInjection;

// ReSharper disable UnusedMember.Global

namespace Aspenlaub.Net.GitHub.CSharp.Krus.Components;

public static class KrusContainerBuilder {
    public static ContainerBuilder UseKrus(this ContainerBuilder builder, string applicationName) {
        builder.RegisterType<BugChaser>().As<IBugChaser>();
        return builder;
    }

    public static IServiceCollection UseKrus(this IServiceCollection services, string applicationName) {
        services.AddTransient<IBugChaser, BugChaser>();
        return services;
    }
}