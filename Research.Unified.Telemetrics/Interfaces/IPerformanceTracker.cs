using Research.Unified.Telemetrics.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Research.Unified.Telemetrics.Interfaces
{
    public interface IPerformanceTracker
    {
        Task<PerformanceResult<TResult>> TrackPerformanceAsync<TData, TResult>(
            string functionName,
            TData data,
            Func<Task<TResult>> operation,
            Dictionary<string, object>? metadata = null);

        Task EmitEventAsync<TData>(PerformanceEvent<TData> performanceEvent);
    }
}
