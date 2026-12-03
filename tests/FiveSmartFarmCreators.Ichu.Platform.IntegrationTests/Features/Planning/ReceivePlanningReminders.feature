@US-27
Feature: Remind planned activities that still lack an application
  As a ranch manager, I want to see the planned activities due in the next few days that still lack an application,
  so that I can apply them on time.

  Background:
    Given a ranch manager with monitored cattle

  Scenario: A pending activity inside the lead time is reminded until its animal has an application
    When the ranch manager schedules the planned activity "Vaccinate heifer" for the monitored cattle in 2 days
    And the ranch manager requests the planning reminders of the ranch with 3 lead days
    Then the request returns status 200
    And the response lists 1 items
    And the planning reminder "Vaccinate heifer" has:
      | field              | value |
      | pendingCattleCount | 1     |
    When the ranch manager records the application of the planned activity "Vaccinate heifer" to the monitored cattle
    And the ranch manager requests the planning reminders of the ranch with 3 lead days
    Then the request returns status 200
    And the response lists 0 items
