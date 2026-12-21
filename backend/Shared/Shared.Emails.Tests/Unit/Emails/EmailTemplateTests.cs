using FluentAssertions;
using Shared.Domain.Emails;
using Shared.Domain.Exceptions;
using Xunit;

namespace Shared.Emails.Tests.Unit.Emails;

public class EmailTemplateTests
{
    [Fact]
    public void A_template_missing_a_field_value_is_rejected_with_an_error_naming_the_field()
    {
        var template = new EmailTemplate("Your tour {{tourName}}", "Hello, your tour {{tourName}} starts on {{startDate}}.");
        var data = new Dictionary<string, string> { ["tourName"] = "Danube walk" };

        var fill = () => template.Fill(data);

        fill.Should().Throw<DomainException>().WithMessage("*startDate*");
    }
}
