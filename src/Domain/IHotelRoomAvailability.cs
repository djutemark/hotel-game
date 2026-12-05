namespace Domain;

// How availability is derived is #10; check-in only needs the answer.
public interface IHotelRoomAvailability
{
    bool IsAvailable(HotelRoom room, int nights);
}
