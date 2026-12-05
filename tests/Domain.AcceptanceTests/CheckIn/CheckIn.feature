Feature: Check in guests
  As the player, I want to check in arriving guests, so that they can stay at my hotel.

  Scenario: Arriving guests wait in the lobby queue in order of arrival
    Given nobody is stationed at the reception station
    When Guest Anna arrives
    And Guest Ben arrives
    Then the lobby queue is Guest Anna, Guest Ben

  Scenario: The next guest goes to the reception station when someone is stationed there
    Given the lobby queue is Guest Anna, Guest Ben
    When the player is stationed at the reception station
    Then the reception station is serving Guest Anna
    And the lobby queue is Guest Ben

  Scenario: The guest asks for an available room when served
    Given Guest Anna wants to stay 3 nights
    When the reception station starts serving Guest Anna
    Then Guest Anna asks for an available room for 3 nights

  Scenario: The player checks in the guest to an available room
    Given room 101 is available
    And the reception station is serving Guest Anna
    When the player picks room 101
    And the player confirms the check-in
    Then Guest Anna goes to room 101

  Scenario: The guest pays for the stay at check-in
    Given the hotel balance is 1000
    And room 101 is available at 100 per night
    And Guest Anna wants to stay 3 nights
    And the reception station is serving Guest Anna
    When the player picks room 101
    And the player confirms the check-in
    Then the hotel balance is 1300

  # Provisional: impressions are only good, neutral or bad until the impression model is designed.
  Scenario Outline: An arriving guest gets an impression of the lobby
    Given the lobby has a quality of <quality>
    And Guest Anna expects a quality of <expectation> from the lobby
    When Guest Anna arrives
    Then Guest Anna has a <impression> impression of the lobby

    Examples:
      | quality | expectation | impression |
      | 2.5     | 2.0         | good       |
      | 2.0     | 2.0         | neutral    |
      | 1.5     | 2.0         | bad        |

  Scenario: The next guest goes to the reception station after a check-in
    Given room 101 is available
    And the reception station is serving Guest Anna
    And the lobby queue is Guest Ben
    When the player picks room 101
    And the player confirms the check-in
    Then the reception station is serving Guest Ben
    And the lobby queue is empty

  Scenario: The player changes the picked room before confirming
    Given room 101 is available
    And room 102 is available
    And the reception station is serving Guest Anna
    When the player picks room 101
    And the player picks room 102
    And the player confirms the check-in
    Then Guest Anna goes to room 102

  Scenario: The player can't pick a room that isn't available
    Given room 101 is not available
    And the reception station is serving Guest Anna
    When the player picks room 101
    Then the pick is rejected

  Scenario: The player leaves the reception station without confirming
    Given room 101 is available
    And the player is stationed at the reception station
    And the reception station is serving Guest Anna
    When the player picks room 101
    And the player leaves the reception station
    Then Guest Anna waits at the reception station
    And Guest Anna has not checked in
