namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.ValueObjects;

/// <summary>
///     The mean activity and temperature of the valid readings captured in the last 24 hours.
/// </summary>
public sealed record HeatRecentWindow(double ActivityMean, double TemperatureMean, int ReadingCount);
