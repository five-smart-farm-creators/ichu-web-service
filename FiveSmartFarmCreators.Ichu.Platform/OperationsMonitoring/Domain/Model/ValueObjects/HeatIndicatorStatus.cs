namespace FiveSmartFarmCreators.Ichu.Platform.OperationsMonitoring.Domain.Model.ValueObjects;

/// <summary>
///     The outcome of the possible-heat evaluation. A heat is only a hypothesis, so every status other than NotEligible still needs professional assessment.
/// </summary>
public enum HeatIndicatorStatus
{
    /// <summary>The animal is not a female heifer or milking cow, so no indicator is evaluated.</summary>
    NotEligible,

    /// <summary>Some baseline day lacks enough valid readings to describe the animal's normal activity and temperature.</summary>
    InsufficientBaseline,

    /// <summary>The recent activity or temperature does not rise above the baseline.</summary>
    NoDeviation,

    /// <summary>The recent activity and temperature both rise above the baseline.</summary>
    PossibleHeat
}
