using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Domain.Emails;

namespace Shared.Infrastructure.Persistence.Emails;

internal static class EmailConfiguration
{
    public static void ConfigureEmails(this ModelBuilder modelBuilder)
    {
        ConfigureEmail(modelBuilder.Entity<Email>());
    }

    private static void ConfigureEmail(EntityTypeBuilder<Email> builder)
    {
        builder.OwnsOne(email => email.Template);
        builder.OwnsMany(email => email.Data, data => data.ToJson());
    }
}
