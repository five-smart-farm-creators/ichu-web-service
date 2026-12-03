namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Interfaces.Rest.Resources;

public sealed record HeatSupportingReadingResource(DateTimeOffset RecordedAt, double ActivityIndex, double BodyTemperature);
