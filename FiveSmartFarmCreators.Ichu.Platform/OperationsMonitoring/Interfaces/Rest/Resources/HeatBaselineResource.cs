namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Interfaces.Rest.Resources;

public sealed record HeatBaselineResource(double ActivityMean, double ActivityStdDev, double TemperatureMean, int Days);
