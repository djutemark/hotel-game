namespace Domain;

public sealed class Guest
{
    public Guest(string name, int nights, double lobbyExpectation)
    {
        throw new NotImplementedException();
    }

    public string Name => throw new NotImplementedException();

    public int Nights => throw new NotImplementedException();

    // Doesn't scale: one property per thing a guest can have an expectation of. Revisit when more are added.
    public double LobbyExpectation => throw new NotImplementedException();

    public IReadOnlyList<Impression> Impressions => throw new NotImplementedException();

    // Stay and HeadingTo are likely to become a state machine (LogicBlocks) as the guest's lifecycle grows.
    public Stay? Stay => throw new NotImplementedException();

    public HotelRoom? HeadingTo => throw new NotImplementedException();
}
