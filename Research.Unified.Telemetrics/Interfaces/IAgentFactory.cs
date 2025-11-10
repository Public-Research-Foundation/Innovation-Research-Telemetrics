using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Research.Unified.Telemetrics.Interfaces
{
    public interface IAgentFactory
    {
        IAgent<TData, TResult>? GetAgent<TData, TResult>(string agentName);
        void RegisterAgent<TData, TResult>(string name, IAgent<TData, TResult> agent);
    }
}
