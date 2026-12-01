using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.Aggregates;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.ValueObjects;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Services;

namespace FiveSmartFarmCreators.Ichu.Platform.Tests.OperationsMonitoring.Domain;

public class HeatIndicatorCalculatorTests
{
    private static readonly Guid RanchId = Guid.Parse("11111111-1111-4111-8111-111111111111");
    private static readonly Guid CattleId = Guid.Parse("7b2e3d1f-1e4c-4d62-8b88-2c3d4e5f6a71");
    private static readonly Guid DeviceId = Guid.Parse("22222222-2222-4222-8222-222222222222");
    private static readonly Guid GatewayId = Guid.Parse("33333333-3333-4333-8333-333333333333");
    private static readonly DateTimeOffset Now = new(2026, 11, 20, 12, 0, 0, TimeSpan.Zero);
    private static readonly HeatDetectionCriterion Criterion = HeatDetectionCriterion.Create(2.0, 0.3, 1).Value!;

    private readonly HeatIndicatorCalculator _calculator = new();

    [Fact]
    public void Evaluate_WhenOneBaselineDayHasNoReadings_IsInsufficientAndGivesNoIndicator()
    {
        var readings = Baseline(38.0, 10, 10, 10, null, 10, 10, 10);
        readings.Add(Reading(Now.AddHours(-2), Valid(30), Valid(38.6)));

        var indicator = _calculator.Evaluate(readings, Now, Criterion);

        Assert.Equal(HeatIndicatorStatus.InsufficientBaseline, indicator.Status);
        Assert.Null(indicator.Baseline);
        Assert.Null(indicator.Recent);
        Assert.Empty(indicator.SupportingReadings);
    }

    [Fact]
    public void Evaluate_WhenRecentReadingsStayAtTheBaseline_IsNoDeviation()
    {
        var readings = Baseline(38.0, 8, 12, 8, 12, 8, 12, 10);
        readings.Add(Reading(Now.AddHours(-1), Valid(10), Valid(38.1)));

        var indicator = _calculator.Evaluate(readings, Now, Criterion);

        Assert.Equal(HeatIndicatorStatus.NoDeviation, indicator.Status);
        Assert.Null(indicator.EstimatedOnsetAt);
        Assert.Empty(indicator.SupportingReadings);
        Assert.Equal(7, indicator.Baseline!.Days);
        Assert.Equal(1, indicator.Recent!.ReadingCount);
    }

    [Fact]
    public void Evaluate_WhenActivityAndTemperatureRiseTogether_IsPossibleHeatWithOnsetAndSupportingReadings()
    {
        // The baseline mean is 10 with a standard deviation of about 1.85, so the activity threshold is about 13.7.
        var readings = Baseline(38.0, 8, 12, 8, 12, 8, 12, 10);
        readings.Add(Reading(Now.AddHours(-5), Valid(11), Valid(38.4)));
        readings.Add(Reading(Now.AddHours(-4), Valid(20), Valid(38.5)));
        readings.Add(Reading(Now.AddHours(-1), Valid(20), Valid(38.6)));

        var indicator = _calculator.Evaluate(readings, Now, Criterion);

        Assert.Equal(HeatIndicatorStatus.PossibleHeat, indicator.Status);
        Assert.Equal(Now.AddHours(-4), indicator.EstimatedOnsetAt);
        Assert.Equal(new[] { Now.AddHours(-4), Now.AddHours(-1) }, indicator.SupportingReadings.Select(reading => reading.RecordedAt));
        Assert.Equal(17, indicator.Recent!.ActivityMean, precision: 9);
        Assert.Equal(3, indicator.Recent.ReadingCount);
    }

    [Theory]
    [InlineData(14.9, HeatIndicatorStatus.NoDeviation)]
    [InlineData(15.0, HeatIndicatorStatus.PossibleHeat)]
    public void Evaluate_WithAFlatBaseline_NeedsActivityOneAndAHalfTimesTheBaselineMean(double recentActivity, HeatIndicatorStatus expected)
    {
        var readings = Baseline(38.0, 10, 10, 10, 10, 10, 10, 10);
        readings.Add(Reading(Now.AddHours(-1), Valid(recentActivity), Valid(38.6)));

        var indicator = _calculator.Evaluate(readings, Now, Criterion);

        Assert.Equal(expected, indicator.Status);
        Assert.Equal(0, indicator.Baseline!.ActivityStdDev, precision: 9);
    }

    [Fact]
    public void Evaluate_WhenTheBaselineIsAtRestAndActivityStaysAtZero_IsNoDeviationDespiteTheTemperature()
    {
        var readings = Baseline(38.0, 0, 0, 0, 0, 0, 0, 0);
        readings.Add(Reading(Now.AddHours(-1), Valid(0), Valid(39.0)));

        var indicator = _calculator.Evaluate(readings, Now, Criterion);

        Assert.Equal(HeatIndicatorStatus.NoDeviation, indicator.Status);
    }

    [Fact]
    public void Evaluate_IgnoresReadingsWhoseActivityOrTemperatureIsInvalid()
    {
        var readings = Baseline(38.0, 10, 10, 10, 10, 10, 10, 10);
        readings.Add(Reading(Now.AddHours(-1), Valid(10), Valid(38.1)));
        readings.Add(Reading(Now.AddHours(-2), Invalid(), Valid(38.9)));
        readings.Add(Reading(Now.AddHours(-3), Valid(40), Invalid()));

        var indicator = _calculator.Evaluate(readings, Now, Criterion);

        Assert.Equal(HeatIndicatorStatus.NoDeviation, indicator.Status);
        Assert.Equal(1, indicator.Recent!.ReadingCount);
    }

    [Fact]
    public void Evaluate_CountsAReadingAtNowAsRecentAndAReadingAt24HoursAsBaseline()
    {
        var readings = Baseline(38.0, 10, 10, 10, 10, 10, 10, 10);
        readings.Add(Reading(Now, Valid(10), Valid(38.1)));
        readings.Add(Reading(Now.AddHours(-24), Valid(10), Valid(38.1)));

        var indicator = _calculator.Evaluate(readings, Now, Criterion);

        Assert.Equal(1, indicator.Recent!.ReadingCount);
    }

    [Fact]
    public void Evaluate_KeepsTheFirstTwentyReadingsAboveTheThresholdInChronologicalOrder()
    {
        var readings = Baseline(38.0, 8, 12, 8, 12, 8, 12, 10);
        for (var minute = 0; minute < 25; minute++)
        {
            readings.Add(Reading(Now.AddMinutes(-120 + minute), Valid(20), Valid(38.5)));
        }

        var indicator = _calculator.Evaluate(readings, Now, Criterion);

        Assert.Equal(HeatIndicatorStatus.PossibleHeat, indicator.Status);
        Assert.Equal(20, indicator.SupportingReadings.Count);
        Assert.Equal(Now.AddMinutes(-120), indicator.EstimatedOnsetAt);
        Assert.Equal(Now.AddMinutes(-101), indicator.SupportingReadings[^1].RecordedAt);
    }

    [Theory]
    [InlineData(AnimalSex.Female, "Heifer", true)]
    [InlineData(AnimalSex.Female, "MilkingCow", true)]
    [InlineData(AnimalSex.Female, "Calf", false)]
    [InlineData(AnimalSex.Female, "FatteningBull", false)]
    [InlineData(AnimalSex.Male, "Heifer", false)]
    public void IsEligible_OnlyForFemaleHeifersAndMilkingCows(AnimalSex sex, string lifeStage, bool expected)
    {
        Assert.Equal(expected, _calculator.IsEligible(sex, lifeStage));
    }

    // One reading per baseline day, from the most recent day; a null entry leaves that day without readings.
    private static List<TelemetryReading> Baseline(double temperature, params double?[] dailyActivity) =>
        dailyActivity
            .Select((activity, day) => (Activity: activity, Day: day))
            .Where(item => item.Activity is not null)
            .Select(item => Reading(Now.AddHours(-24 * (item.Day + 1) - 12), Valid(item.Activity!.Value), Valid(temperature)))
            .ToList();

    private static Measurement Valid(double value) => Measurement.From(value, null).Value!;

    private static Measurement Invalid() => Measurement.From(null, "Sensor fault").Value!;

    private static TelemetryReading Reading(DateTimeOffset recordedAt, Measurement activity, Measurement temperature) =>
        TelemetryReading.Create(
            Guid.NewGuid(),
            DeviceId,
            recordedAt,
            temperature,
            activity,
            Measurement.Absent(),
            Measurement.Absent(),
            Measurement.Absent(),
            Measurement.Absent(),
            PositionMeasurement.Absent(),
            GatewayId,
            RanchId,
            CattleId,
            recordedAt).Value!;
}
