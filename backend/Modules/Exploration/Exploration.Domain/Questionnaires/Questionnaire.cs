using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.Questionnaires;

public sealed class Questionnaire : AggregateRoot
{
    public Guid AuthorId { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public QuestionnaireStatus Status { get; private set; }

    private Questionnaire()
    {
        Name = null!;
        Description = null!;
    }

    public Questionnaire(Guid authorId, string name, string description)
        : base(Guid.NewGuid())
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A tour survey requires a name.");
        }
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("A tour survey requires a description.");
        }

        AuthorId = authorId;
        Name = name;
        Description = description;
        Status = QuestionnaireStatus.Draft;
    }

    public void Publish()
    {
        if (Status == QuestionnaireStatus.Published)
        {
            throw new DomainException("Only a draft or closed tour survey can be published.");
        }

        Status = QuestionnaireStatus.Published;
    }

    public void Close()
    {
        if (Status != QuestionnaireStatus.Published)
        {
            throw new DomainException("Only a published tour survey can be closed.");
        }

        Status = QuestionnaireStatus.Closed;
    }

    public void EnsureDeletable(bool hasToursCreated)
    {
        if (Status == QuestionnaireStatus.Published)
        {
            throw new DomainException("A published tour survey cannot be deleted.");
        }
        if (hasToursCreated)
        {
            throw new DomainException("A tour survey from which a tour was created cannot be deleted.");
        }
    }

    public void EnsureOpenForAnswers()
    {
        if (Status != QuestionnaireStatus.Published)
        {
            throw new DomainException("Answers can be changed only while the tour survey is published.");
        }
    }

    public void EnsureAcceptsAnswer(bool touristAlreadyAnswered)
    {
        if (Status != QuestionnaireStatus.Published)
        {
            throw new DomainException("Only a published tour survey accepts answers.");
        }
        if (touristAlreadyAnswered)
        {
            throw new DomainException("A tourist can answer a tour survey only once.");
        }
    }
}
