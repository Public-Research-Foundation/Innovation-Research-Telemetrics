# PerformanceTracking

A generic, extensible performance tracking and agent framework for .NET 8.0 applications with built-in OpenTelemetry integration.

## Features

- 🎯 **Generic Performance Tracking** - Track any function or business operation with typed data
- 🔍 **OpenTelemetry Integration** - Built-in distributed tracing and metrics collection
- 🤖 **Extensible Agent Framework** - Create specialized agents for different competition types
- 📊 **Competition Platform Ready** - Pre-built models for speed tests, accuracy tests, and business metrics
- ⚡ **Easy Integration** - Simple setup with dependency injection extensions
- 🎪 **Vendor Neutral** - Export telemetry data to any OpenTelemetry-compatible backend

## Quick Start

### Installation

```bash
dotnet add package YourCompany.PerformanceTracking
```

### Basic Usage

```csharp
var builder = Host.CreateApplicationBuilder(args);

// Add performance tracking with OpenTelemetry
builder.Services.AddPerformanceTracking(options =>
{
    options.ServiceName = "MyCompetitionPlatform";
    options.EnableConsoleExporter = true;
});

// Register competition agents
builder.Services.AddCompetitionAgent<SpeedTestData, SpeedTestResult>("SpeedTest");

var host = builder.Build();
var tracker = host.Services.GetRequiredService<IPerformanceTracker>();

// Track a performance function
var result = await tracker.TrackPerformanceAsync(
    "CalculateScore",
    new SpeedTestData 
    { 
        CompetitionId = "SpeedComp2024",
        ParticipantId = "User123",
        ProcessingSpeed = 150.5
    },
    async () =>
    {
        // Your business logic here
        await Task.Delay(100);
        return new SpeedTestResult { Score = 95.5, IsQualified = true };
    });
```

## Supported Competition Types

- **Speed Tests** - Measure processing speed and efficiency
- **Accuracy Tests** - Track precision and correctness
- **Efficiency Metrics** - Monitor resource usage and optimization
- **Business Metrics** - Track value changes and performance against targets
- **Innovation Challenges** - Score creativity and solution complexity

## Configuration

### OpenTelemetry Exporters

The framework supports any OpenTelemetry-compatible backend:

- **Jaeger** - Distributed tracing
- **Prometheus** - Metrics collection
- **Console** - Development debugging
- **Azure Monitor**, **Datadog**, **New Relic** - Cloud providers

### Custom Agents

Create specialized agents for your competition types:

```csharp
public class MyCustomAgent : BaseAgent<MyData, MyResult>
{
    public override string AgentName => "MyCustomAgent";

    protected override async Task<MyResult> ExecuteAsync(PerformanceEvent<MyData> performanceEvent)
    {
        // Your custom competition logic
        return await ProcessCompetition(performanceEvent.Data);
    }
}
```

## Project Structure

```
PerformanceTracking/
├── Models/                 # Data models (CompetitionData, PerformanceEvent, etc.)
├── Interfaces/            # Core interfaces (IAgent, IPerformanceTracker)
├── Services/              # Implementations (PerformanceTracker, AgentFactory)
├── Agents/                # Agent base classes and implementations
├── Config/                # Configuration options
└── Extensions/            # DI extension methods
```

## Requirements

- .NET 8.0
- OpenTelemetry 1.8.1+
- Microsoft.Extensions.DependencyInjection

## License

MIT License - see LICENSE file for details.

## Contributing

Please read CONTRIBUTING.md for details on our code of conduct and the process for submitting pull requests.

## Support

For support and questions:
- Create an issue on GitHub

---

**Start tracking your competition performance with enterprise-grade observability today!** 🚀