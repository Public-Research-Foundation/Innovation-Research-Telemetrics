using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Research.Unified.Telemetrics.Models
{
    // Base competition result
    public abstract record CompetitionResult
    {
        public string CompetitionId { get; init; } = string.Empty;
        public string ParticipantId { get; init; } = string.Empty;
        public double OverallScore { get; init; }
        public bool IsQualified { get; init; }
        public int Rank { get; init; }
        public DateTime CompletionTime { get; init; } = DateTime.UtcNow;
        public Dictionary<string, double> MetricScores { get; init; } = new();
        public string[] Feedback { get; init; } = Array.Empty<string>();
    }

    // Specific competition result models
    public record SpeedTestResult : CompetitionResult
    {
        public double SpeedScore { get; init; }
        public double AccuracyScore { get; init; }
        public double EfficiencyScore { get; init; }
        public double FinalScore => (SpeedScore + AccuracyScore + EfficiencyScore) / 3.0;
        public TimeSpan TimeTaken { get; init; }
    }

    public record AccuracyTestResult : CompetitionResult
    {
        public double AccuracyPercentage { get; init; }
        public int QuestionsAttempted { get; init; }
        public int CorrectAnswers { get; init; }
        public double TimeBonus { get; init; }
        public double FinalScore => AccuracyPercentage + TimeBonus;
    }

    public record EfficiencyResult : CompetitionResult
    {
        public double ResourceEfficiency { get; init; }
        public double TimeEfficiency { get; init; }
        public double CostEfficiency { get; init; }
        public double OverallEfficiency => (ResourceEfficiency + TimeEfficiency + CostEfficiency) / 3.0;
    }

    public record InnovationResult : CompetitionResult
    {
        public int CreativityScore { get; init; }
        public int PracticalityScore { get; init; }
        public int InnovationScore { get; init; }
        public double FinalScore => (CreativityScore + PracticalityScore + InnovationScore) / 3.0;
        public string[] JudgeComments { get; init; } = Array.Empty<string>();
    }

    // Generic business result
    public record BusinessResult<T> : CompetitionResult
    {
        public T? ResultValue { get; init; }
        public double ValueImprovement { get; init; }
        public bool TargetAchieved { get; init; }
        public double PerformanceAgainstTarget { get; init; }
    }
}
