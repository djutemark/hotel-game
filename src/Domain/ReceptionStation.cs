namespace Domain;

public sealed class ReceptionStation
{
    public bool IsStationed => throw new NotImplementedException();

    public Guest? GuestAtStation => throw new NotImplementedException();

    public Guest? ServedGuest => throw new NotImplementedException();

    public RoomRequest? Request => throw new NotImplementedException();

    public Room? PickedRoom => throw new NotImplementedException();
}
