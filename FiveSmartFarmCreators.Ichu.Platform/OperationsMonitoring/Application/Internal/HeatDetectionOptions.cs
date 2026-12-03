namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Application.Internal;

/// <summary>
///     Thresholds of the possible-heat indicator, bound from the "HeatDetection" configuration section. The defaults are placeholders until the team validates them.
/// </summary>
public class HeatDetectionOptions
{
    public const string SectionName = "HeatDetection";

    public double ActivitySigma { get; set; } = 2.0;

    public double TemperatureRiseC { get; set; } = 0.3;

    public int MinReadingsPerDay { get; set; } = 1;
}
