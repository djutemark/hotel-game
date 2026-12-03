namespace Domain;

public sealed class Guest
{
    public Guest(string name, int nights, double lobbyExpectation)
    {
        throw new NotImplementedException();
    }

    public string Name => throw new NotImplementedException();

    public int Nights => throw new NotImplementedException();

    public double LobbyExpectation => throw new NotImplementedException();

    public IReadOnlyList<Impression> Impressions => throw new NotImplementedException();

    public Stay? Stay => throw new NotImplementedException();

    public Room? HeadingTo => throw new NotImplementedException();
}
