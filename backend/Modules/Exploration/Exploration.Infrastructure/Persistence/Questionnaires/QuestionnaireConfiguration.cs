using Exploration.Domain.Questionnaires;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exploration.Infrastructure.Persistence.Questionnaires;

internal static class QuestionnaireConfiguration
{
    public static void ConfigureQuestionnaires(this ModelBuilder modelBuilder)
    {
        ConfigureQuestionnaire(modelBuilder.Entity<Questionnaire>());
    }

    private static void ConfigureQuestionnaire(EntityTypeBuilder<Questionnaire> builder)
    {
        builder.Property(questionnaire => questionnaire.Name).HasMaxLength(200);
        builder.Property(questionnaire => questionnaire.Status).HasConversion<string>().HasMaxLength(20);
    }
}
