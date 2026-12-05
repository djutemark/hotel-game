namespace Domain;

// Provisional: impressions are only good, neutral or bad until the impression model is designed.
public sealed record Impression(ImpressionSubject Subject, ImpressionKind Kind);

public enum ImpressionSubject
{
    Lobby,
}

public enum ImpressionKind
{
    Bad,
    Neutral,
    Good,
}
