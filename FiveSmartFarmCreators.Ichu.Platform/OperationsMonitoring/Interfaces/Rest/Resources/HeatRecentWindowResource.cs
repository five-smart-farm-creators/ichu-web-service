namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Interfaces.Rest.Resources;

public sealed record HeatRecentWindowResource(double ActivityMean, double TemperatureMean, int ReadingCount);
