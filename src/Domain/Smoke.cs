namespace Domain;

public class Smoke
{
    public bool IsRunning { get; private set; }

    public void Start() => IsRunning = true;
}
