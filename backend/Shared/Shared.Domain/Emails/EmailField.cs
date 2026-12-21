namespace Shared.Domain.Emails;

public sealed record EmailField
{
    public string Name { get; private init; }
    public string Value { get; private init; }

    private EmailField()
    {
        Name = null!;
        Value = null!;
    }

    public EmailField(string name, string value)
    {
        Name = name;
        Value = value;
    }
}
