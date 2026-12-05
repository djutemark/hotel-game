namespace Domain;

// Likely to become a state machine (LogicBlocks) as the station's states grow.
public sealed class ReceptionStation
{
    public bool IsStationed => throw new NotImplementedException();

    public Guest? GuestAtStation => throw new NotImplementedException();

    public Guest? ServedGuest => throw new NotImplementedException();

    public HotelRoomRequest? Request => throw new NotImplementedException();

    public HotelRoom? PickedHotelRoom => throw new NotImplementedException();

    public bool PickHotelRoom(int roomNumber) => throw new NotImplementedException();

    public void ConfirmCheckIn() => throw new NotImplementedException();
}
