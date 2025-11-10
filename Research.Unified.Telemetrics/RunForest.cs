using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Research.Unified.Telemetrics.Extension;
using Research.Unified.Telemetrics.Interfaces;
using Research.Unified.Telemetrics.Models;

namespace Research.Unified.Telemetrics
{
    internal class RunForest
    {
        static async Task Main(string[] args)
        {

            var builder = Host.CreateApplicationBuilder(args);

            builder.Services.AddPerformanceTracking(options =>
            {
                options.ServiceName = "CompetitionPlatform";
                options.EnableConsoleExporter = true;
            });

            // Register specific competition agents
            builder.Services.AddCompetitionAgent<SpeedTestData, SpeedTestResult>("SpeedTest");
            builder.Services.AddCompetitionAgent<AccuracyTestData, AccuracyTestResult>("AccuracyTest");
            builder.Services.AddCompetitionAgent<BusinessModelData<double>, BusinessResult<double>>("BusinessMetrics");

            var host = builder.Build();

            var tracker = host.Services.GetRequiredService<IPerformanceTracker>();

            // Track speed test performance
            var speedResult = await tracker.TrackPerformanceAsync(
                "ProcessSpeedTest",
                new SpeedTestData
                {
                    CompetitionId = "SpeedComp2024",
                    ParticipantId = "User123",
                    ProcessingSpeed = 150.5,
                    ItemsProcessed = 1000,
                    ProcessingTime = TimeSpan.FromSeconds(30),
                    Accuracy = 98.5,
                    AlgorithmUsed = "QuickSort"
                },
                async () =>
                {
                    // Simulate speed test processing
                    await Task.Delay(100);
                    return new SpeedTestResult
                    {
                        CompetitionId = "SpeedComp2024",
                        ParticipantId = "User123",
                        SpeedScore = 95.0,
                        AccuracyScore = 98.0,
                        EfficiencyScore = 92.0,
                        TimeTaken = TimeSpan.FromSeconds(28.5),
                        IsQualified = true,
                        Rank = 1
                    };
                },
                new Dictionary<string, object>
                {
                    ["test_type"] = "algorithm_speed",
                    ["max_time"] = 60,
                    ["min_accuracy"] = 95.0
                });

            // Track business metrics
            var businessResult = await tracker.TrackPerformanceAsync(
                "CalculateROI",
                new BusinessModelData<double>
                {
                    CompetitionId = "BusinessMetrics2024",
                    ParticipantId = "Analyst456",
                    BusinessValue = 250000.0,
                    ValueType = "Revenue",
                    PreviousValue = 200000.0,
                    ValueChange = 25.0
                },
                async () =>
                {
                    await Task.Delay(50);
                    return new BusinessResult<double>
                    {
                        CompetitionId = "BusinessMetrics2024",
                        ParticipantId = "Analyst456",
                        ResultValue = 0.25, // 25% ROI
                        ValueImprovement = 25.0,
                        TargetAchieved = true,
                        PerformanceAgainstTarget = 110.0, // 10% above target
                        OverallScore = 95.5,
                        IsQualified = true,
                        Rank = 2
                    };
                });

            Console.WriteLine($"Speed Test Score: {speedResult.Result?.FinalScore}");
            Console.WriteLine($"Business ROI: {businessResult.Result?.ResultValue:P2}");
        }
    }
}
