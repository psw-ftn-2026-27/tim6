using System.Text.RegularExpressions;
using Shared.Domain.Exceptions;

namespace Shared.Domain.Emails;

public sealed record EmailTemplate
{
    // A field is a name in double braces, e.g. {{tourName}}.
    private static readonly Regex FieldPattern = new(@"\{\{(\w+)\}\}");

    public string Subject { get; private init; }
    public string Body { get; private init; }

    private EmailTemplate()
    {
        Subject = null!;
        Body = null!;
    }

    public EmailTemplate(string subject, string body)
    {
        if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(body))
        {
            throw new DomainException("An email template requires a subject and a body.");
        }

        Subject = subject;
        Body = body;
    }

    public EmailTemplate Fill(IReadOnlyDictionary<string, string> data)
    {
        return new EmailTemplate(FillFields(Subject, data), FillFields(Body, data));
    }

    private static string FillFields(string text, IReadOnlyDictionary<string, string> data)
    {
        return FieldPattern.Replace(text, match =>
        {
            var field = match.Groups[1].Value;
            if (!data.TryGetValue(field, out var value))
            {
                throw new DomainException($"The email template field '{field}' has no value.");
            }

            return value;
        });
    }
}
