using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Application.Internal.OutboundServices;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Application.QueryServices;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.Aggregates;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.Errors;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.Queries;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.ValueObjects;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Repositories;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Services;
using FiveSmartFarmCreators.Ichu.Platform.Shared.Application.Model;
using Microsoft.Extensions.Options;

namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Application.Internal.QueryServices;

/// <summary>
///     Evaluates the possible-heat indicator of an animal for accounts that may read its ranch monitoring. The window ends at the server time, so the indicator reflects the last 24 hours.
/// </summary>
public class HeatIndicatorQueryService(
    IMonitoringAccessControl accessControl,
    ICattleLookup cattleLookup,
    ITelemetryReadingRepository readings,
    HeatIndicatorCalculator calculator,
    IOptions<HeatDetectionOptions> heatOptions,
    IOptions<OperationsMonitoringOptions> monitoringOptions,
    TimeProvider clock) : IHeatIndicatorQueryService
{
    // The seven baseline days and the recent day together.
    private static readonly TimeSpan HistoryWindow = TimeSpan.FromDays(8);

    /// <inheritdoc />
    public async Task<Result<HeatIndicator>> Handle(GetHeatIndicatorQuery query, CancellationToken cancellationToken)
    {
        if (await accessControl.GetCurrentAccountIdAsync(cancellationToken) is not { } accountId)
        {
            return Result<HeatIndicator>.Failure(OperationsMonitoringErrors.Unauthenticated);
        }

        if (!await accessControl.CanAccessRanchAsync(accountId, query.RanchId, MonitoringPermission.ReadMonitoring, cancellationToken))
        {
            return Result<HeatIndicator>.Failure(OperationsMonitoringErrors.Forbidden);
        }

        var animal = await cattleLookup.FindProfileAsync(query.RanchId, query.CattleId, cancellationToken);
        if (animal is null)
        {
            return Result<HeatIndicator>.Failure(OperationsMonitoringErrors.AnimalNotFound);
        }

        var criterion = HeatDetectionCriterion.Create(
            heatOptions.Value.ActivitySigma,
            heatOptions.Value.TemperatureRiseC,
            heatOptions.Value.MinReadingsPerDay);
        if (criterion.IsFailure)
        {
            return Result<HeatIndicator>.Failure(criterion.DomainError);
        }

        if (!calculator.IsEligible(animal.Sex, animal.LifeStage))
        {
            return Result<HeatIndicator>.Success(HeatIndicator.NotEligible(criterion.Value!));
        }

        var now = clock.GetUtcNow();
        var history = await ReadHistoryAsync(query.CattleId, now, cancellationToken);
        return Result<HeatIndicator>.Success(calculator.Evaluate(history, now, criterion.Value!));
    }

    private async Task<List<TelemetryReading>> ReadHistoryAsync(Guid cattleId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        // The period end is exclusive, so one microsecond past the instant keeps a reading captured exactly at now.
        var period = new TimePeriod(now - HistoryWindow, MonitoringTime.Normalize(now).AddMicroseconds(1));
        var pageSize = monitoringOptions.Value.MaximumPageSize;
        var readingsOfPeriod = new List<TelemetryReading>();
        IReadOnlyList<TelemetryReading> page;
        do
        {
            page = await readings.FindByCattleAsync(cattleId, period, readingsOfPeriod.Count, pageSize, cancellationToken);
            readingsOfPeriod.AddRange(page);
        }
        while (page.Count == pageSize);

        return readingsOfPeriod;
    }
}
