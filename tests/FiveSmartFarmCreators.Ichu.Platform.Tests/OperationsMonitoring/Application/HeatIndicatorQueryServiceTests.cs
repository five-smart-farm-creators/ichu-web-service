using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Application.Internal;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Application.Internal.OutboundServices;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Application.Internal.QueryServices;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.Aggregates;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.Errors;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.Queries;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.ValueObjects;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Repositories;
using FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Services;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace FiveSmartFarmCreators.Ichu.Platform.Tests.OperationsMonitoring.Application;

public class HeatIndicatorQueryServiceTests
{
    private static readonly Guid RanchId = Guid.Parse("11111111-1111-4111-8111-111111111111");
    private static readonly Guid CattleId = Guid.Parse("7b2e3d1f-1e4c-4d62-8b88-2c3d4e5f6a71");
    private static readonly Guid DeviceId = Guid.Parse("22222222-2222-4222-8222-222222222222");
    private static readonly Guid GatewayId = Guid.Parse("33333333-3333-4333-8333-333333333333");
    private static readonly Guid AccountId = Guid.Parse("44444444-4444-4444-8444-444444444444");
    private static readonly DateTimeOffset Now = new(2026, 11, 20, 12, 0, 0, TimeSpan.Zero);

    private readonly FakeAccess _access = new() { AccountId = AccountId, CanRead = true };
    private readonly FakeCattle _cattle = new();
    private readonly FakeReadings _readings = new();
    private readonly HeatDetectionOptions _heat = new();
    private readonly OperationsMonitoringOptions _monitoring = new() { MaximumPageSize = 2 };

    [Fact]
    public async Task Handle_ReadsEveryPageOfTheEightDaysBeforeNow()
    {
        _cattle.Profile = Profile(AnimalSex.Female, "Heifer");
        _readings.Stored.AddRange(BaselineReadings());
        _readings.Stored.Add(Reading(Now.AddHours(-2), 20, 38.5));
        _readings.Stored.Add(Reading(Now.AddHours(-1), 20, 38.6));

        var result = await Service().Handle(new GetHeatIndicatorQuery(RanchId, CattleId), CancellationToken.None);

        Assert.Equal(HeatIndicatorStatus.PossibleHeat, result.Value!.Status);
        Assert.Equal(2, result.Value.Recent!.ReadingCount);
        Assert.Equal(Now.AddDays(-8), _readings.Periods[0].From);
    }

    [Fact]
    public async Task Handle_ForAnAnimalThatIsNotAFemaleHeiferOrMilkingCow_IsNotEligibleAndReadsNoTelemetry()
    {
        _cattle.Profile = Profile(AnimalSex.Male, "Heifer");

        var result = await Service().Handle(new GetHeatIndicatorQuery(RanchId, CattleId), CancellationToken.None);

        Assert.Equal(HeatIndicatorStatus.NotEligible, result.Value!.Status);
        Assert.Empty(_readings.Periods);
    }

    [Fact]
    public async Task Handle_ForAnUnknownAnimal_IsNotFound()
    {
        var result = await Service().Handle(new GetHeatIndicatorQuery(RanchId, CattleId), CancellationToken.None);

        Assert.Equal(OperationsMonitoringErrors.AnimalNotFound.Code, result.DomainError.Code);
    }

    [Fact]
    public async Task Handle_WithoutReadAccess_IsForbidden()
    {
        _cattle.Profile = Profile(AnimalSex.Female, "Heifer");
        _access.CanRead = false;

        var result = await Service().Handle(new GetHeatIndicatorQuery(RanchId, CattleId), CancellationToken.None);

        Assert.Equal(OperationsMonitoringErrors.Forbidden.Code, result.DomainError.Code);
    }

    [Fact]
    public async Task Handle_WithoutAVerifiedAccount_IsUnauthenticated()
    {
        _cattle.Profile = Profile(AnimalSex.Female, "Heifer");
        _access.AccountId = null;

        var result = await Service().Handle(new GetHeatIndicatorQuery(RanchId, CattleId), CancellationToken.None);

        Assert.Equal(OperationsMonitoringErrors.Unauthenticated.Code, result.DomainError.Code);
    }

    [Fact]
    public async Task Handle_WithThresholdSettingsOutOfRange_ReportsTheConfigurationError()
    {
        _cattle.Profile = Profile(AnimalSex.Female, "Heifer");
        _heat.ActivitySigma = 0;

        var result = await Service().Handle(new GetHeatIndicatorQuery(RanchId, CattleId), CancellationToken.None);

        Assert.Equal(OperationsMonitoringErrors.HeatDetectionCriterionInvalid.Code, result.DomainError.Code);
    }

    private HeatIndicatorQueryService Service() =>
        new(_access, _cattle, _readings, new HeatIndicatorCalculator(), Options.Create(_heat), Options.Create(_monitoring),
            new FakeTimeProvider(Now));

    private static CattleProfileSnapshot Profile(AnimalSex sex, string lifeStage) =>
        new(CattleId, RanchId, sex, lifeStage, new DateOnly(2025, 3, 1));

    // Seven baseline days with a mean activity of 10 and a spread that gives an activity threshold of about 13.7.
    private static IEnumerable<TelemetryReading> BaselineReadings() =>
        new double[] { 8, 12, 8, 12, 8, 12, 10 }
            .Select((activity, day) => Reading(Now.AddHours(-24 * (day + 1) - 12), activity, 38.0));

    private static TelemetryReading Reading(DateTimeOffset recordedAt, double activity, double temperature) =>
        TelemetryReading.Create(
            Guid.NewGuid(),
            DeviceId,
            recordedAt,
            Measurement.From(temperature, null).Value!,
            Measurement.From(activity, null).Value!,
            Measurement.Absent(),
            Measurement.Absent(),
            Measurement.Absent(),
            Measurement.Absent(),
            PositionMeasurement.Absent(),
            GatewayId,
            RanchId,
            CattleId,
            recordedAt).Value!;

    private sealed class FakeAccess : IMonitoringAccessControl
    {
        public Guid? AccountId { get; set; }

        public bool CanRead { get; set; }

        public Task<Guid?> GetCurrentAccountIdAsync(CancellationToken cancellationToken) => Task.FromResult(AccountId);

        public Task<bool> CanAccessRanchAsync(Guid accountId, Guid ranchId, MonitoringPermission permission, CancellationToken cancellationToken) =>
            Task.FromResult(CanRead);
    }

    private sealed class FakeCattle : ICattleLookup
    {
        public CattleProfileSnapshot? Profile { get; set; }

        public Task<CattleSnapshot?> FindAsync(Guid cattleId, CancellationToken cancellationToken) =>
            throw new NotSupportedException("The heat indicator reads the reproductive profile only.");

        public Task<CattleProfileSnapshot?> FindProfileAsync(Guid ranchId, Guid cattleId, CancellationToken cancellationToken) =>
            Task.FromResult(Profile);

        public Task<bool> LotBelongsToRanchAsync(Guid lotId, Guid ranchId, CancellationToken cancellationToken) =>
            throw new NotSupportedException("The heat indicator never checks lots.");
    }

    private sealed class FakeReadings : ITelemetryReadingRepository
    {
        public List<TelemetryReading> Stored { get; } = [];

        public List<TimePeriod> Periods { get; } = [];

        public Task<IReadOnlyList<TelemetryReading>> FindByCattleAsync(Guid cattleId, TimePeriod period, int skip, int take, CancellationToken cancellationToken = default)
        {
            Periods.Add(period);
            IReadOnlyList<TelemetryReading> page = Stored
                .Where(reading => reading.CattleId == cattleId && reading.RecordedAt >= period.From && reading.RecordedAt < period.To)
                .OrderBy(reading => reading.RecordedAt)
                .Skip(skip)
                .Take(take)
                .ToList();
            return Task.FromResult(page);
        }

        public Task AddAsync(TelemetryReading reading, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("The heat indicator only reads readings.");

        public Task<TelemetryReading?> FindByDeviceAndReadingIdAsync(Guid deviceId, Guid readingId, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("The heat indicator only reads readings.");

        public Task<IReadOnlyList<TelemetryReading>> FindByDeviceAndReadingIdsAsync(Guid deviceId, IReadOnlyCollection<Guid> readingIds, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("The heat indicator only reads readings.");

        public Task<int> CountByCattleAsync(Guid cattleId, TimePeriod period, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("The heat indicator only reads readings.");

        public Task<DateTimeOffset?> FindOldestRecordedAtByCattleAsync(Guid cattleId, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("The heat indicator only reads readings.");

        public Task<TelemetryReading?> FindLatestByCattleAsync(Guid cattleId, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("The heat indicator only reads readings.");

        public Task<TelemetryReading?> FindLatestValidByCattleAsync(Guid cattleId, TelemetryField field, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("The heat indicator only reads readings.");

        public Task<TelemetryReading?> FindLatestByDeviceAsync(Guid deviceId, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("The heat indicator only reads readings.");

        public Task<IReadOnlyList<TelemetryReading>> FindAttributedByRanchAsync(Guid ranchId, TimePeriod period, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("The heat indicator only reads readings.");
    }
}
