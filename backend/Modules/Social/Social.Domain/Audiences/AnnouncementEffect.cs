namespace Social.Domain.Audiences;

/// <summary>
/// The effect of one announcement on the members who received it. It is calculated on reading and never stored.
/// </summary>
public sealed record AnnouncementEffect(int ReceivedCount, int ReadCount, int StartedCount, int CompletedCount);
