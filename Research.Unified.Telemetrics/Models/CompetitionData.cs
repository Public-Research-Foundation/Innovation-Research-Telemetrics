using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Research.Unified.Telemetrics.Models
{
    // Base competition data model
    public abstract record CompetitionData
    {
        public string CompetitionId { get; init; } = string.Empty;
        public string ParticipantId { get; init; } = string.Empty;
        public string SessionId { get; init; } = Guid.NewGuid().ToString();
        public DateTime StartTime { get; init; } = DateTime.UtcNow;
        public Dictionary<string, object> CustomMetrics { get; init; } = new();
    }

    // Specific competition data models
    public record SpeedTestData : CompetitionData
    {
        public double ProcessingSpeed { get; init; } // Items per second
        public int ItemsProcessed { get; init; }
        public TimeSpan ProcessingTime { get; init; }
        public double Accuracy { get; init; } // Percentage
        public string AlgorithmUsed { get; init; } = string.Empty;
    }

    public record AccuracyTestData : CompetitionData
    {
        public int TotalQuestions { get; init; }
        public int CorrectAnswers { get; init; }
        public double AccuracyPercentage => TotalQuestions > 0 ? (CorrectAnswers / (double)TotalQuestions) * 100 : 0;
        public Dictionary<string, bool> QuestionResults { get; init; } = new();
        public TimeSpan TimeTaken { get; init; }
    }

    public record EfficiencyData : CompetitionData
    {
        public double ResourceUsage { get; init; } // CPU/Memory usage
        public double EnergyConsumption { get; init; } // If applicable
        public int OperationsCompleted { get; init; }
        public TimeSpan TotalTime { get; init; }
        public double EfficiencyScore => OperationsCompleted > 0 ? OperationsCompleted / TotalTime.TotalSeconds : 0;
    }

    public record InnovationData : CompetitionData
    {
        public string SolutionType { get; init; } = string.Empty;
        public int CreativityScore { get; init; }
        public int ComplexityLevel { get; init; }
        public string[] FeaturesImplemented { get; init; } = Array.Empty<string>();
        public string SolutionDescription { get; init; } = string.Empty;
    }

    // Generic business model for tracking values
    public record BusinessModelData<T> : CompetitionData
    {
        public T BusinessValue { get; init; } = default!;
        public string ValueType { get; init; } = typeof(T).Name;
        public object? PreviousValue { get; init; }
        public object? ExpectedValue { get; init; }
        public double ValueChange { get; init; }
    }
}
