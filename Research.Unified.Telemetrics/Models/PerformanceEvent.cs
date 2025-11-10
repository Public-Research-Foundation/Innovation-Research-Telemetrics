using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Research.Unified.Telemetrics.Models
{
    public record PerformanceEvent<TData>
    {
        public string EventId { get; init; } = Guid.NewGuid().ToString();
        public string EventName { get; init; } = string.Empty;
        public string FunctionName { get; init; } = string.Empty;
        public TData Data { get; init; } = default!;
        public DateTime Timestamp { get; init; } = DateTime.UtcNow;
        public Dictionary<string, object> Metadata { get; init; } = new();
        public string CompetitionId { get; init; } = string.Empty;
        public string ParticipantId { get; init; } = string.Empty;
    }
}
