using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenTelemetry.Trace;
using Research.Unified.Telemetrics.Config;
using Research.Unified.Telemetrics.Interfaces;
using Research.Unified.Telemetrics.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Research.Unified.Telemetrics.Services
{
    public class PerformanceTracker : IPerformanceTracker
    {
        private readonly Tracer _tracer;
        private readonly ILogger<PerformanceTracker> _logger;
        private readonly PerformanceTrackingOptions _options;

        public PerformanceTracker(
            TracerProvider tracerProvider,
            ILogger<PerformanceTracker> logger,
            IOptions<PerformanceTrackingOptions> options)
        {
            _tracer = tracerProvider.GetTracer(_options.ServiceName);
            _logger = logger;
            _options = options.Value;
        }

        public async Task<PerformanceResult<TResult>> TrackPerformanceAsync<TData, TResult>(
            string functionName,
            TData data,
            Func<Task<TResult>> operation,
            Dictionary<string, object>? metadata = null)
        {
            using var activity = _tracer.StartActivity(functionName);

            var startTime = DateTime.UtcNow;
            var performanceEvent = new PerformanceEvent<TData>
            {
                EventName = $"{functionName}.Execution",
                FunctionName = functionName,
                Data = data,
                Metadata = metadata ?? new Dictionary<string, object>(),
                Timestamp = startTime
            };

            try
            {
                activity?.SetTag("function.name", functionName);
                activity?.SetTag("data.type", typeof(TData).Name);

                // Add custom metrics to activity
                foreach (var (key, value) in performanceEvent.Metadata)
                {
                    activity?.SetTag($"metadata.{key}", value.ToString());
                }

                var result = await operation();
                var duration = DateTime.UtcNow - startTime;

                activity?.SetTag("duration.ms", duration.TotalMilliseconds);
                activity?.SetTag("success", true);

                return new PerformanceResult<TResult>
                {
                    EventId = performanceEvent.EventId,
                    Result = result,
                    Duration = duration,
                    IsSuccessful = true,
                    Metrics = new Dictionary<string, object>
                    {
                        ["duration_ms"] = duration.TotalMilliseconds,
                        ["success"] = true
                    }
                };
            }
            catch (Exception ex)
            {
                var duration = DateTime.UtcNow - startTime;

                activity?.SetTag("success", false);
                activity?.SetTag("error.message", ex.Message);
                activity?.SetStatus(ActivityStatusCode.Error);

                _logger.LogError(ex, "Performance tracking failed for {FunctionName}", functionName);

                return new PerformanceResult<TResult>
                {
                    EventId = performanceEvent.EventId,
                    Duration = duration,
                    IsSuccessful = false,
                    ErrorMessage = ex.Message,
                    Metrics = new Dictionary<string, object>
                    {
                        ["duration_ms"] = duration.TotalMilliseconds,
                        ["success"] = false
                    }
                };
            }
        }

        public async Task EmitEventAsync<TData>(PerformanceEvent<TData> performanceEvent)
        {
            using var activity = _tracer.StartActivity(performanceEvent.EventName);

            activity?.SetTag("event.id", performanceEvent.EventId);
            activity?.SetTag("event.name", performanceEvent.EventName);
            activity?.SetTag("function.name", performanceEvent.FunctionName);
            activity?.SetTag("competition.id", performanceEvent.CompetitionId);
            activity?.SetTag("participant.id", performanceEvent.ParticipantId);

            foreach (var (key, value) in performanceEvent.Metadata)
            {
                activity?.SetTag($"event.metadata.{key}", value.ToString());
            }

            _logger.LogInformation(
                "Performance event emitted: {EventName} for function {FunctionName}",
                performanceEvent.EventName,
                performanceEvent.FunctionName);

            await Task.CompletedTask;
        }
    }
