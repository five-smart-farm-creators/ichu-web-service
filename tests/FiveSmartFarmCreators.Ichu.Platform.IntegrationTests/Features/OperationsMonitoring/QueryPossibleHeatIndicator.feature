@US-18
Feature: Query the possible heat indicator of an animal
  As a veterinarian, I want to see when the activity and body temperature of a heifer or milking cow rise together,
  so that I can assess a possible heat as a hypothesis.

  Background:
    Given a verified ranch manager with a ranch
    And cattle "Heifer 12" is registered in the ranch

  Scenario: A heifer without readings has no heat indicator because its baseline is incomplete
    When the ranch manager requests the possible heat indicator of the cattle "Heifer 12"
    Then the request returns status 200
    And the response has:
      | field                       | value                |
      | status                      | InsufficientBaseline |
      | baseline                    | null                 |
      | recent                      | null                 |
      | criterion.activitySigma     | 2                    |
      | criterion.temperatureRiseC  | 0.3                  |
      | criterion.minReadingsPerDay | 1                    |
