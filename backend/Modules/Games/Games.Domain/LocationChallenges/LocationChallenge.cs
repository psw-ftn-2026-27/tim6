using Games.Domain.Challenges;
using Shared.Domain.Exceptions;

namespace Games.Domain.LocationChallenges;

public sealed class LocationChallenge : ThemedChallenge
{
    private const int MaxNameLength = 200;
    private const int MinHiddenPoints = 1;

    private readonly List<HiddenPoint> _hiddenPoints = [];

    public string Name { get; private set; }
    public int Xp { get; private set; }
    public IReadOnlyList<HiddenPoint> HiddenPoints => _hiddenPoints;

    protected override string KindName => "location challenge";

    // The same fixed activation radius as a quiz (G22 requirements, to be confirmed for G21).
    public override int ActivationRadiusInMeters => 50;

    private LocationChallenge()
    {
        Name = null!;
    }

    public LocationChallenge(string name, int xp, List<HiddenPoint> hiddenPoints, ThemeAndDuration themeAndDuration)
        : base(Guid.NewGuid())
    {
        Validate(name, xp, hiddenPoints, themeAndDuration);

        Name = name;
        Xp = xp;
        _hiddenPoints.AddRange(hiddenPoints);
        ThemeAndDuration = themeAndDuration;
    }

    public void Edit(string name, int xp, List<HiddenPoint> hiddenPoints, ThemeAndDuration themeAndDuration)
    {
        if (Status != ChallengeStatus.Draft)
        {
            throw new DomainException("Only a draft location challenge can be edited.");
        }
        Validate(name, xp, hiddenPoints, themeAndDuration);

        Name = name;
        Xp = xp;
        _hiddenPoints.Clear();
        _hiddenPoints.AddRange(hiddenPoints);
        ThemeAndDuration = themeAndDuration;
    }

    private static void Validate(string name, int xp, List<HiddenPoint> hiddenPoints,
        ThemeAndDuration themeAndDuration)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A location challenge requires a name.");
        }
        if (name.Length > MaxNameLength)
        {
            throw new DomainException($"A location challenge name has at most {MaxNameLength} characters.");
        }
        if (xp <= 0)
        {
            throw new DomainException("A location challenge rewards a positive amount of XP.");
        }
        if (xp > MaxXp)
        {
            throw new DomainException($"A location challenge rewards at most {MaxXp} XP.");
        }
        if (hiddenPoints is null || hiddenPoints.Count < MinHiddenPoints)
        {
            throw new DomainException($"A location challenge has at least {MinHiddenPoints} hidden point.");
        }
        EnsureThemeAndDuration(themeAndDuration);
    }
}
