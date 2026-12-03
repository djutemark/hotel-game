namespace Domain;

// How availability is derived is #10; check-in only needs the answer.
public interface IRoomAvailability
{
    bool IsAvailable(Room room, int nights);
}
