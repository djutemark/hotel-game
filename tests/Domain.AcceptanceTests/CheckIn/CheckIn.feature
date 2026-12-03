Feature: Check in guests
  As the player, I want to check in arriving guests, so that they can stay at my hotel.

  Scenario: Arriving guests wait in the lobby queue in order of arrival
    Given nobody is stationed at the reception station
    When Guest Anna arrives
    And Guest Ben arrives
    Then the lobby queue is Guest Anna, Guest Ben
