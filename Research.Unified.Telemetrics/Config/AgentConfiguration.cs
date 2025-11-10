using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Research.Unified.Telemetrics.Config
{
    public class AgentConfiguration
    {
        public int MaxConcurrentOperations { get; set; } = 10;
        public TimeSpan DefaultTimeout { get; set; } = TimeSpan.FromMinutes(5);
        public bool EnableRetryLogic { get; set; } = true;
        public int MaxRetryCount { get; set; } = 3;
    }
}
