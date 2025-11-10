using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Research.Unified.Telemetrics.Config;
using Research.Unified.Telemetrics.Interfaces;
using Research.Unified.Telemetrics.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Research.Unified.Telemetrics.Extension
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddPerformanceTracking(
            this IServiceCollection services,
            Action<PerformanceTrackingOptions>? configureOptions = null)
        {
            // Configure options
            services.Configure<PerformanceTrackingOptions>(options =>
            {
                configureOptions?.Invoke(options);
            });

            // Register core services
            services.TryAddSingleton<IAgentFactory, AgentFactory>();
            services.TryAddScoped<IPerformanceTracker, PerformanceTracker>();

            // Configure OpenTelemetry
            services.AddOpenTelemetry()
                .WithTracing(tracerProviderBuilder =>
                {
                    tracerProviderBuilder
                        .AddSource("PerformanceTracking")
                        .ConfigureResource(resource => resource
                            .AddService("PerformanceTrackingService"))
                        .AddAspNetCoreInstrumentation()
                        .AddConsoleExporter();
                })
                .WithMetrics(metricsProviderBuilder =>
                {
                    metricsProviderBuilder
                        .AddMeter("PerformanceTracking.Metrics")
                        .AddConsoleExporter();
                });

            return services;
        }

        public static IServiceCollection AddAgent<TAgent, TData, TResult>(
            this IServiceCollection services,
            string agentName)
            where TAgent : class, IAgent<TData, TResult>
        {
            services.AddScoped<TAgent>();
            services.AddScoped<IAgent<TData, TResult>>(sp => sp.GetRequiredService<TAgent>());

            services.AddSingleton(sp =>
            {
                var factory = sp.GetRequiredService<IAgentFactory>();
                var agent = sp.GetRequiredService<TAgent>();
                factory.RegisterAgent<TData, TResult>(agentName, agent);
                return agent;
            });

            return services;
        }

        public static IServiceCollection AddCompetitionAgent<TData, TResult>(
            this IServiceCollection services,
            string competitionType)
            where TData : class
        {
            return services.AddAgent<CompetitionAgent<TData, TResult>, TData, TResult>($"CompetitionAgent_{competitionType}");
        }
    }
}
