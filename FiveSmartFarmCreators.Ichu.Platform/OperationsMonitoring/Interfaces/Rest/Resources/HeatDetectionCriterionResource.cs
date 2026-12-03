namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Interfaces.Rest.Resources;

public sealed record HeatDetectionCriterionResource(double ActivitySigma, double TemperatureRiseC, int MinReadingsPerDay);
