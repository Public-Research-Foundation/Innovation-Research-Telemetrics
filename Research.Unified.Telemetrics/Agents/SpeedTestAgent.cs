using Research.Unified.Telemetrics.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Research.Unified.Telemetrics.Agents
{
    public class SpeedTestAgent : BaseAgent<SpeedTestData, SpeedTestResult>
    {
        public override string AgentName => "SpeedTestAgent";

        protected override async Task<SpeedTestResult> ExecuteAsync(PerformanceEvent<SpeedTestData> performanceEvent)
        {
            var data = performanceEvent.Data;

            // Calculate scores based on speed test metrics
            var speedScore = CalculateSpeedScore(data.ProcessingSpeed);
            var accuracyScore = CalculateAccuracyScore(data.Accuracy);
            var efficiencyScore = CalculateEfficiencyScore(data.ItemsProcessed, data.ProcessingTime);

            await Task.Delay(10); // Simulate processing

            return new SpeedTestResult
            {
                CompetitionId = data.CompetitionId,
                ParticipantId = data.ParticipantId,
                SpeedScore = speedScore,
                AccuracyScore = accuracyScore,
                EfficiencyScore = efficiencyScore,
                TimeTaken = data.ProcessingTime,
                OverallScore = (speedScore + accuracyScore + efficiencyScore) / 3.0,
                IsQualified = (speedScore + accuracyScore + efficiencyScore) / 3.0 >= 70.0,
                Rank = 0, // Would be calculated based on all participants
                MetricScores = new Dictionary<string, double>
                {
                    ["speed"] = speedScore,
                    ["accuracy"] = accuracyScore,
                    ["efficiency"] = efficiencyScore
                }
            };
        }

        private double CalculateSpeedScore(double processingSpeed)
        {
            // Normalize speed to a 0-100 scale
            return Math.Min(processingSpeed / 2.0, 100.0);
        }

        private double CalculateAccuracyScore(double accuracy)
        {
            return accuracy; // Already a percentage
        }

        private double CalculateEfficiencyScore(int itemsProcessed, TimeSpan processingTime)
        {
            var itemsPerSecond = itemsProcessed / processingTime.TotalSeconds;
            return Math.Min(itemsPerSecond * 10, 100.0);
        }
    }
