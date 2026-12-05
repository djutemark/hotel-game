namespace Domain.AcceptanceTests.CheckIn;

// Check-in doesn't care how availability is derived (#10).
public sealed class FakeHotelRoomAvailability : IHotelRoomAvailability
{
    private readonly HashSet<int> _unavailable = [];

    public void MarkUnavailable(int roomNumber) => _unavailable.Add(roomNumber);

    public bool IsAvailable(HotelRoom room, int nights) => !_unavailable.Contains(room.Number);
}
