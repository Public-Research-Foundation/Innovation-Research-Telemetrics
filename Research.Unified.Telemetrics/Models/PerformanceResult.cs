using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Research.Unified.Telemetrics.Models
{
    public record PerformanceResult<TResult>
    {
        public string EventId { get; init; } = string.Empty;
        public TResult? Result { get; init; }
        public TimeSpan Duration { get; init; }
        public bool IsSuccessful { get; init; } = true;
        public string? ErrorMessage { get; init; }
        public Dictionary<string, object> Metrics { get; init; } = new();
    }
}
