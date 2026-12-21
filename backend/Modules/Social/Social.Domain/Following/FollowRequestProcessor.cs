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

    /// <summary>
    /// Returns only the follows that are still missing, so accepting a request again after an
    /// interrupted attempt does not create a second follow.
    /// </summary>
    public List<Follow> Accept(
        FollowRequest request,
        Guid actorId,
        FollowRequest? reversePendingRequest,
        Follow? existingFollow,
        Follow? reverseExistingFollow)
    {
        var follow = request.Accept(actorId);
        var missingFollows = new List<Follow>();

        if (existingFollow is null)
        {
            missingFollows.Add(follow);
        }

        if (reversePendingRequest is not null && reverseExistingFollow is null)
        {
            missingFollows.Add(new Follow(reversePendingRequest.SenderId, reversePendingRequest.RecipientId));
        }

        return missingFollows;
    }

    /// <summary>
    /// Returns the sender's follow of the recipient to remove, or null when there is none. The follow
    /// exists only when an earlier acceptance wrote it but failed to delete the request.
    /// </summary>
    public Follow? Reject(FollowRequest request, Guid actorId, Follow? existingFollow)
    {
        request.EnsureCanBeRejectedBy(actorId);
        return existingFollow;
    }

    /// <summary>
    /// Returns the sender's follow of the recipient to remove, or null when there is none. The follow
    /// exists only when an earlier acceptance wrote it but failed to delete the request.
    /// </summary>
    public Follow? Cancel(FollowRequest request, Guid actorId, Follow? existingFollow)
    {
        request.EnsureCanBeCancelledBy(actorId);
        return existingFollow;
    }
}
