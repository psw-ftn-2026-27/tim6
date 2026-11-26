using Shared.Domain.Exceptions;

namespace Social.Domain.Following;

public sealed class FollowRequestProcessor
{
    public FollowRequestOutcome Send(
        Guid senderId,
        Guid recipientId,
        Follow? existingFollow,
        FollowRequest? pendingRequest,
        Follow? recipientFollowsSender)
    {
        if (existingFollow is not null)
        {
            throw new DomainException("The user already follows the other user.");
        }

        if (pendingRequest is not null)
        {
            throw new DomainException("A follow request is already pending.");
        }

        if (recipientFollowsSender is not null)
        {
            return new FollowRequestOutcome(null, new Follow(senderId, recipientId));
        }

        return new FollowRequestOutcome(new FollowRequest(senderId, recipientId), null);
    }

    public List<Follow> Accept(FollowRequest request, Guid actorId, FollowRequest? reversePendingRequest)
    {
        var follows = new List<Follow> { request.Accept(actorId) };

        if (reversePendingRequest is not null)
        {
            follows.Add(new Follow(reversePendingRequest.SenderId, reversePendingRequest.RecipientId));
        }

        return follows;
    }
}
