namespace Social.Application.Audiences;

public interface IAudienceAnnouncementReadRepository
{
    Task<List<Guid>> GetAnnouncedTourIdsAsync(Guid authorId);
}
