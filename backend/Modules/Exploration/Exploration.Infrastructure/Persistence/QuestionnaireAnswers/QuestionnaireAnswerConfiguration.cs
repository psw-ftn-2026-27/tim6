using Exploration.Domain.QuestionnaireAnswers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exploration.Infrastructure.Persistence.QuestionnaireAnswers;

internal static class QuestionnaireAnswerConfiguration
{
    public static void ConfigureQuestionnaireAnswers(this ModelBuilder modelBuilder)
    {
        ConfigureQuestionnaireAnswer(modelBuilder.Entity<QuestionnaireAnswer>());
    }

    private static void ConfigureQuestionnaireAnswer(EntityTypeBuilder<QuestionnaireAnswer> builder)
    {
        builder.HasIndex(answer => new { answer.QuestionnaireId, answer.TouristId }).IsUnique();
        builder.PrimitiveCollection(answer => answer.Difficulties)
            .ElementType(difficulty => difficulty.HasConversion<string>());
        builder.OwnsOne(answer => answer.Location);
        builder.Property(answer => answer.Transport).HasConversion<string>().HasMaxLength(20);
    }
}
