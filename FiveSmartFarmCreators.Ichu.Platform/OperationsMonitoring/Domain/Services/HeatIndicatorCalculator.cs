using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.Aggregates;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.ValueObjects;

namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Services;

/// <summary>
///     Compares the last 24 hours of an animal with the seven days before them. A rise of activity and body temperature together suggests a possible heat, which a professional must assess.
/// </summary>
public sealed class HeatIndicatorCalculator
{
    private const int BaselineDays = 7;
    private const int MaximumSupportingReadings = 20;
    private const double FlatBaselineFactor = 1.5;

    // Equal readings can average to a value that differs in the last digit, so a spread this small counts as none.
    private const double FlatSpreadTolerance = 1e-9;

    private static readonly TimeSpan RecentWindow = TimeSpan.FromHours(24);
    private static readonly TimeSpan BaselineWindow = TimeSpan.FromDays(BaselineDays);
    private static readonly string[] EligibleLifeStages = ["Heifer", "MilkingCow"];

    public bool IsEligible(AnimalSex sex, string lifeStage) =>
        sex == AnimalSex.Female && EligibleLifeStages.Contains(lifeStage);

    /// <summary>
    ///     Takes readings captured at any time. Only readings whose activity and body temperature are both valid take part.
    /// </summary>
    public HeatIndicator Evaluate(IReadOnlyList<TelemetryReading> readings, DateTimeOffset now, HeatDetectionCriterion criterion)
    {
        var recentStart = now - RecentWindow;
        var samples = ValidSamples(readings);
        var baseline = samples
            .Where(sample => sample.Reading.RecordedAt > recentStart - BaselineWindow && sample.Reading.RecordedAt <= recentStart)
            .ToList();
        if (!HasEnoughReadingsEachDay(baseline, recentStart, criterion.MinReadingsPerDay))
        {
            return new HeatIndicator(HeatIndicatorStatus.InsufficientBaseline, criterion, null, null, null, []);
        }

        var normal = Summarize(baseline);
        var recent = samples
            .Where(sample => sample.Reading.RecordedAt > recentStart && sample.Reading.RecordedAt <= now)
            .OrderBy(sample => sample.Reading.RecordedAt)
            .ToList();
        if (recent.Count == 0)
        {
            return new HeatIndicator(HeatIndicatorStatus.NoDeviation, criterion, null, normal, null, []);
        }

        var window = new HeatRecentWindow(
            recent.Average(sample => sample.Activity),
            recent.Average(sample => sample.Temperature),
            recent.Count);
        var activityThreshold = ActivityThreshold(normal, criterion);
        var supporting = recent
            .Where(sample => sample.Activity >= activityThreshold)
            .Take(MaximumSupportingReadings)
            .ToList();
        // A baseline at rest has a zero threshold, so activity must also rise above it.
        var rose = window.ActivityMean > normal.ActivityMean
            && window.ActivityMean >= activityThreshold
            && window.TemperatureMean >= normal.TemperatureMean + criterion.TemperatureRiseC
            && supporting.Count > 0;
        return rose
            ? new HeatIndicator(
                HeatIndicatorStatus.PossibleHeat,
                criterion,
                supporting[0].Reading.RecordedAt,
                normal,
                window,
                supporting.Select(sample => sample.Reading).ToList())
            : new HeatIndicator(HeatIndicatorStatus.NoDeviation, criterion, null, normal, window, []);
    }

    private sealed record Sample(TelemetryReading Reading, double Activity, double Temperature);

    private static List<Sample> ValidSamples(IEnumerable<TelemetryReading> readings) =>
        readings
            .Where(reading => reading.ActivityIndex.IsValid && reading.BodyTemperature.IsValid)
            .Select(reading => new Sample(reading, reading.ActivityIndex.Value!.Value, reading.BodyTemperature.Value!.Value))
            .ToList();

    // The seven buckets tile the baseline window, so a day without enough readings makes the whole baseline unreliable.
    private static bool HasEnoughReadingsEachDay(IReadOnlyList<Sample> baseline, DateTimeOffset recentStart, int minimumPerDay) =>
        Enumerable.Range(0, BaselineDays).All(day =>
        {
            var dayEnd = recentStart - TimeSpan.FromHours(24 * day);
            var dayStart = dayEnd - TimeSpan.FromHours(24);
            return baseline.Count(sample => sample.Reading.RecordedAt > dayStart && sample.Reading.RecordedAt <= dayEnd) >= minimumPerDay;
        });

    private static HeatBaseline Summarize(IReadOnlyList<Sample> baseline)
    {
        var activityMean = baseline.Average(sample => sample.Activity);
        var activityDeviation = Math.Sqrt(baseline.Average(sample => Math.Pow(sample.Activity - activityMean, 2)));
        return new HeatBaseline(activityMean, activityDeviation, baseline.Average(sample => sample.Temperature), BaselineDays);
    }

    private static double ActivityThreshold(HeatBaseline baseline, HeatDetectionCriterion criterion) =>
        baseline.ActivityStdDev < FlatSpreadTolerance
            ? baseline.ActivityMean * FlatBaselineFactor
            : baseline.ActivityMean + criterion.ActivitySigma * baseline.ActivityStdDev;
}
