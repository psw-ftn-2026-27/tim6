namespace Shared.Domain.Emails;

public sealed class Email : AggregateRoot
{
    public const string LinkField = "link";

    private readonly List<EmailField> _data = [];

    public Guid RecipientId { get; private init; }
    public EmailTemplate Template { get; private set; }
    public IReadOnlyList<EmailField> Data => _data;
    public string? LinkPath { get; private set; }
    public DateTime CreatedAt { get; private init; }

    private Email()
    {
        Template = null!;
    }

    public Email(Guid recipientId, EmailTemplate template, IReadOnlyDictionary<string, string> data,
        string? linkPath)
        : base(Guid.NewGuid())
    {
        RecipientId = recipientId;
        Template = template;
        _data = data.Select(field => new EmailField(field.Key, field.Value)).ToList();
        LinkPath = linkPath;
        CreatedAt = DateTime.UtcNow;
    }

    // The link field is reserved: it always comes from the link path, so a template that uses
    // it for an email without a path is missing a field.
    public EmailTemplate Compose(string clientBaseUrl)
    {
        var values = _data
            .Where(field => field.Name != LinkField)
            .ToDictionary(field => field.Name, field => field.Value);
        if (LinkPath is not null)
        {
            values[LinkField] = $"{clientBaseUrl.TrimEnd('/')}/{LinkPath.TrimStart('/')}";
        }

        return Template.Fill(values);
    }
}
