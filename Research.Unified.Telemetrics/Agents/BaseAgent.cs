using Research.Unified.Telemetrics.Interfaces;
using Research.Unified.Telemetrics.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Research.Unified.Telemetrics.Agents
{
    public abstract class BaseAgent<TData, TResult> : IAgent<TData, TResult>
    {
        public abstract string AgentName { get; }

        protected virtual Task<bool> ValidateInputAsync(PerformanceEvent<TData> performanceEvent)
        {
            return Task.FromResult(true);
        }

        protected virtual Task<Dictionary<string, object>> PreProcessAsync(PerformanceEvent<TData> performanceEvent)
        {
            return Task.FromResult(new Dictionary<string, object>());
        }

        protected virtual Task<Dictionary<string, object>> PostProcessAsync(PerformanceEvent<TData> performanceEvent, TResult result)
        {
            return Task.FromResult(new Dictionary<string, object>());
        }

        public virtual async Task<bool> CanHandleAsync(PerformanceEvent<TData> performanceEvent)
        {
            return await ValidateInputAsync(performanceEvent);
        }

        public async Task<PerformanceResult<TResult>> ProcessAsync(PerformanceEvent<TData> performanceEvent)
        {
            var startTime = DateTime.UtcNow;

            try
            {
                if (!await CanHandleAsync(performanceEvent))
                {
                    throw new InvalidOperationException($"Agent {AgentName} cannot handle this event");
                }

                var preProcessMetrics = await PreProcessAsync(performanceEvent);

                var result = await ExecuteAsync(performanceEvent);

                var postProcessMetrics = await PostProcessAsync(performanceEvent, result);

                var duration = DateTime.UtcNow - startTime;

                return new PerformanceResult<TResult>
                {
                    EventId = performanceEvent.EventId,
                    Result = result,
                    Duration = duration,
                    IsSuccessful = true,
                    Metrics = preProcessMetrics
                        .Concat(postProcessMetrics)
                        .ToDictionary(x => x.Key, x => x.Value)
                };
            }
            catch (Exception ex)
            {
                var duration = DateTime.UtcNow - startTime;
                return new PerformanceResult<TResult>
                {
                    EventId = performanceEvent.EventId,
                    Duration = duration,
                    IsSuccessful = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        protected abstract Task<TResult> ExecuteAsync(PerformanceEvent<TData> performanceEvent);
    }
