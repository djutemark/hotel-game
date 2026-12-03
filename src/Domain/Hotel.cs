namespace Domain;

public sealed class Hotel
{
    public Hotel(IHotelRoomAvailability roomAvailability, decimal balance, Lobby lobby)
    {
        throw new NotImplementedException();
    }

    public decimal Balance => throw new NotImplementedException();

    public Lobby Lobby => throw new NotImplementedException();

    public Player Player => throw new NotImplementedException();

    public void AddHotelRoom(HotelRoom room) => throw new NotImplementedException();

    public void Arrive(Guest guest) => throw new NotImplementedException();
}
