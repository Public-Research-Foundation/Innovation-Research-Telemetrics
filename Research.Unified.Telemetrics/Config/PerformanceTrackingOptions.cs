using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Research.Unified.Telemetrics.Config
{
    public class PerformanceTrackingOptions
    {
        public bool EnableConsoleExporter { get; set; } = true;
        public bool EnableMetrics { get; set; } = true;
        public bool EnableTracing { get; set; } = true;
        public string ServiceName { get; set; } = "PerformanceTrackingService";
        public Dictionary<string, object> DefaultTags { get; set; } = new();
        public AgentConfiguration AgentConfig { get; set; } = new();
    }
}
