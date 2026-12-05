namespace Domain.AcceptanceTests.CheckIn;

// Lets setup steps come in any order before the first action.
public sealed class CheckInContext
{
    private const decimal DefaultPricePerNight = 100m;
    private const int DefaultNights = 1;
    private const double DefaultQuality = 0.0;

    private readonly FakeHotelRoomAvailability _availability = new();
    private readonly List<HotelRoom> _rooms = [];
    private readonly Dictionary<string, GuestSetup> _guestSetups = [];
    private readonly Dictionary<string, Guest> _guests = [];
    private decimal _balance;
    private double _lobbyQuality = DefaultQuality;
    private Hotel? _hotel;

    public bool? LastPickAccepted { get; set; }

    public Hotel Hotel => _hotel ??= BuildHotel();

    // The first slice has a single reception station.
    public ReceptionStation ReceptionStation => Hotel.Lobby.ReceptionDesks.Single().Stations.Single();

    public void SetBalance(decimal balance) => Configure(() => _balance = balance);

    public void SetLobbyQuality(double quality) => Configure(() => _lobbyQuality = quality);

    public void AddHotelRoom(int number, decimal? pricePerNight = null, bool available = true) => Configure(() =>
    {
        _rooms.Add(new HotelRoom(number, pricePerNight ?? DefaultPricePerNight));
        if (!available)
        {
            _availability.MarkUnavailable(number);
        }
    });

    public void SetNights(string guestName, int nights) => SetupFor(guestName).Nights = nights;

    public void SetLobbyExpectation(string guestName, double quality) => SetupFor(guestName).LobbyExpectation = quality;

    public Guest Guest(string name)
    {
        if (!_guests.TryGetValue(name, out var guest))
        {
            var setup = SetupFor(name);
            guest = new Guest(name, setup.Nights, setup.LobbyExpectation);
            _guests[name] = guest;
        }

        return guest;
    }

    private GuestSetup SetupFor(string guestName)
    {
        if (_guests.ContainsKey(guestName))
        {
            throw new InvalidOperationException($"Guest {guestName} already exists; set them up before they act.");
        }

        if (!_guestSetups.TryGetValue(guestName, out var setup))
        {
            setup = new GuestSetup();
            _guestSetups[guestName] = setup;
        }

        return setup;
    }

    private void Configure(Action configure)
    {
        if (_hotel is not null)
        {
            throw new InvalidOperationException("The hotel is already in play; configure it before any action.");
        }

        configure();
    }

    private Hotel BuildHotel()
    {
        var lobby = new Lobby(_lobbyQuality, [new ReceptionDesk([new ReceptionStation()])]);
        var hotel = new Hotel(_availability, _balance, lobby);
        foreach (var room in _rooms)
        {
            hotel.AddHotelRoom(room);
        }

        return hotel;
    }

    private sealed class GuestSetup
    {
        public int Nights { get; set; } = DefaultNights;

        public double LobbyExpectation { get; set; } = DefaultQuality;
    }
}
