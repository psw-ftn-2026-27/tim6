using Shared.Domain.Exceptions;
using Social.Domain.Following;

namespace Social.Domain.Stories;

public sealed class StoryLikeProcessor
{
    public void Like(Story story, Guid userId, Follow? followOfAuthor, DateTime now)
    {
        if (followOfAuthor is null)
        {
            throw new DomainException("Only a follower of the author can like their story.");
        }

        story.Like(userId, now);
    }
}
