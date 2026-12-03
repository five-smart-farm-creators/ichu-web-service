namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.ValueObjects;

/// <summary>
///     The normal activity and body temperature of an animal over its baseline days, which the recent readings are compared with.
/// </summary>
public sealed record HeatBaseline(double ActivityMean, double ActivityStdDev, double TemperatureMean, int Days);
