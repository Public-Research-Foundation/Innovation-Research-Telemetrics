using Research.Unified.Telemetrics.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Research.Unified.Telemetrics.Interfaces
{
    public interface IAgent<TData, TResult>
    {
        string AgentName { get; }
        Task<PerformanceResult<TResult>> ProcessAsync(PerformanceEvent<TData> performanceEvent);
        Task<bool> CanHandleAsync(PerformanceEvent<TData> performanceEvent);
    }
}
