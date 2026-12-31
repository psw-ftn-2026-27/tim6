using Games.Domain.Challenges;
using Games.Domain.Quizzes;
using Shared.Domain.Exceptions;

namespace Games.Domain.Stories;

// What an administrator enters for one episode. A draft may be incomplete, so every part may be
// missing; whether they are all there is checked when the story is published (P1). A price that is
// given must be within its limits (P2).
public sealed record EpisodeContent
{
    private const int MinPrice = 1;
    private const int MaxPrice = 100;

    public string? Title { get; private init; }
    public string? StoryPart { get; private init; }
    public Location? Location { get; private init; }
    public Question? Question { get; private init; }
    public int? Price { get; private init; }

    private EpisodeContent() { }

    public EpisodeContent(string? title, string? storyPart, Location? location, Question? question, int? price)
    {
        if (price < MinPrice || price > MaxPrice)
        {
            throw new DomainException($"An episode costs between {MinPrice} and {MaxPrice} coins.");
        }

        Title = string.IsNullOrWhiteSpace(title) ? null : title;
        StoryPart = string.IsNullOrWhiteSpace(storyPart) ? null : storyPart;
        Location = location;
        Question = question;
        Price = price;
    }

    // The location and the question are copied, because the stored content of an episode is replaced
    // as a whole and its parts cannot belong to the old and the new content at once.
    internal EpisodeContent WithoutPrice()
    {
        return new EpisodeContent(
            Title,
            StoryPart,
            Location is null ? null : Location with { },
            Question is null
                ? null
                : new Question(Question.Text, Question.Options.Select(option => option with { }).ToList()),
            null);
    }
}
