using Research.Unified.Telemetrics.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Research.Unified.Telemetrics.Services
{
    public class AgentFactory : IAgentFactory
    {
        private readonly Dictionary<string, object> _agents = new();
        private readonly IServiceProvider _serviceProvider;

        public AgentFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IAgent<TData, TResult>? GetAgent<TData, TResult>(string agentName)
        {
            var key = $"{agentName}_{typeof(TData).Name}_{typeof(TResult).Name}";
            return _agents.TryGetValue(key, out var agent) ? (IAgent<TData, TResult>)agent : null;
        }

        public void RegisterAgent<TData, TResult>(string name, IAgent<TData, TResult> agent)
        {
            var key = $"{name}_{typeof(TData).Name}_{typeof(TResult).Name}";
            _agents[key] = agent;
        }

        public TAgent? GetAgent<TAgent>() where TAgent : class
        {
            return _serviceProvider.GetService(typeof(TAgent)) as TAgent;
        }
    }
}
