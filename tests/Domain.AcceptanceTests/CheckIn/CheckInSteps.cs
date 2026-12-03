using Reqnroll;

namespace Domain.AcceptanceTests.CheckIn;

[Binding]
public sealed class CheckInSteps(CheckInContext context)
{
    private Hotel Hotel => context.Hotel;

    [Given("the hotel balance is {decimal}")]
    public void GivenTheHotelBalanceIs(decimal balance) => context.SetBalance(balance);

    [Given("room {int} is available")]
    public void GivenRoomIsAvailable(int number) => context.AddHotelRoom(number);

    [Given("room {int} is available at {decimal} per night")]
    public void GivenRoomIsAvailableAtPerNight(int number, decimal pricePerNight) => context.AddHotelRoom(number, pricePerNight);

    [Given("room {int} is not available")]
    public void GivenRoomIsNotAvailable(int number) => context.AddHotelRoom(number, available: false);

    [Given("the lobby has a quality of {double}")]
    public void GivenTheLobbyHasAQualityOf(double quality) => context.SetLobbyQuality(quality);

    [Given("Guest {word} wants to stay {int} nights")]
    public void GivenGuestWantsToStayNights(string name, int nights) => context.SetNights(name, nights);

    [Given("Guest {word} expects a quality of {double} from the lobby")]
    public void GivenGuestExpectsAQualityOfFromTheLobby(string name, double quality) => context.SetLobbyExpectation(name, quality);

    [Given("nobody is stationed at the reception station")]
    public void GivenNobodyIsStationedAtTheReceptionStation() => Assert.False(context.ReceptionStation.IsStationed);

    [Given("the player is stationed at the reception station")]
    public void GivenThePlayerIsStationedAtTheReceptionStation() => Hotel.Player.TakeReceptionStation(context.ReceptionStation);

    [Given("the reception station is serving Guest {word}")]
    [When("the reception station starts serving Guest {word}")]
    public void GivenTheReceptionStationIsServingGuest(string name)
    {
        if (!context.ReceptionStation.IsStationed)
        {
            Hotel.Player.TakeReceptionStation(context.ReceptionStation);
        }

        Hotel.Arrive(context.Guest(name));
        Assert.Same(context.Guest(name), context.ReceptionStation.ServedGuest);
    }

    [Given(@"^the lobby queue is (Guest .+)$")]
    public void GivenTheLobbyQueueIs(string guests)
    {
        foreach (var name in ParseGuestNames(guests))
        {
            Hotel.Arrive(context.Guest(name));
        }
    }

    [When("Guest {word} arrives")]
    public void WhenGuestArrives(string name) => Hotel.Arrive(context.Guest(name));

    [When("the player is stationed at the reception station")]
    public void WhenThePlayerIsStationedAtTheReceptionStation() => Hotel.Player.TakeReceptionStation(context.ReceptionStation);

    [When("the player leaves the reception station")]
    public void WhenThePlayerLeavesTheReceptionStation() => Hotel.Player.LeaveReceptionStation();

    [When("the player picks room {int}")]
    public void WhenThePlayerPicksRoom(int number) => context.LastPickAccepted = context.ReceptionStation.PickHotelRoom(number);

    [When("the player confirms the check-in")]
    public void WhenThePlayerConfirmsTheCheckIn() => context.ReceptionStation.ConfirmCheckIn();

    [Then(@"^the lobby queue is (Guest .+)$")]
    public void ThenTheLobbyQueueIs(string guests) =>
        Assert.Equal(ParseGuestNames(guests), Hotel.Lobby.Queue.Select(guest => guest.Name));

    [Then("the lobby queue is empty")]
    public void ThenTheLobbyQueueIsEmpty() => Assert.Empty(Hotel.Lobby.Queue);

    [Then("the reception station is serving Guest {word}")]
    public void ThenTheReceptionStationIsServingGuest(string name) =>
        Assert.Same(context.Guest(name), context.ReceptionStation.ServedGuest);

    [Then("Guest {word} asks for an available room for {int} nights")]
    public void ThenGuestAsksForAnAvailableRoomForNights(string name, int nights) =>
        Assert.Equal(new HotelRoomRequest(context.Guest(name), nights), context.ReceptionStation.Request);

    [Then("Guest {word} goes to room {int}")]
    public void ThenGuestGoesToRoom(string name, int number) =>
        Assert.Equal(number, context.Guest(name).HeadingTo?.Number);

    [Then("the hotel balance is {decimal}")]
    public void ThenTheHotelBalanceIs(decimal balance) => Assert.Equal(balance, Hotel.Balance);

    [Then("the pick is rejected")]
    public void ThenThePickIsRejected() => Assert.False(context.LastPickAccepted);

    [Then("Guest {word} waits at the reception station")]
    public void ThenGuestWaitsAtTheReceptionStation(string name)
    {
        Assert.Same(context.Guest(name), context.ReceptionStation.GuestAtStation);
        Assert.Null(context.ReceptionStation.ServedGuest);
    }

    [Then("Guest {word} has not checked in")]
    public void ThenGuestHasNotCheckedIn(string name) => Assert.Null(context.Guest(name).Stay);

    [Then("Guest {word} has a {word} impression of the lobby")]
    public void ThenGuestHasAnImpressionOfTheLobby(string name, string kind) =>
        Assert.Contains(
            new Impression(ImpressionSubject.Lobby, Enum.Parse<ImpressionKind>(kind, ignoreCase: true)),
            context.Guest(name).Impressions);

    private static IEnumerable<string> ParseGuestNames(string guests) =>
        guests.Split(',', StringSplitOptions.TrimEntries)
            .Select(guest => guest.StartsWith("Guest ", StringComparison.Ordinal)
                ? guest["Guest ".Length..]
                : throw new ArgumentException($"Expected 'Guest <name>', got '{guest}'."));
}
