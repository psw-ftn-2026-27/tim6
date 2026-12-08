using FluentAssertions;
using Shared.Domain.Emails;
using Xunit;

namespace Shared.Emails.Tests.Unit.Emails;

public class EmailTests
{
    [Fact]
    public void A_composed_email_carries_the_full_link_from_the_client_address_and_the_module_path()
    {
        var email = new Email(Guid.NewGuid(), new EmailTemplate("Your tour is ready", "Hello, open your tour: {{link}}"),
            new Dictionary<string, string>(), "/tours/42");

        var composed = email.Compose("http://localhost:4200");

        composed.Body.Should().Be("Hello, open your tour: http://localhost:4200/tours/42");
    }
}
