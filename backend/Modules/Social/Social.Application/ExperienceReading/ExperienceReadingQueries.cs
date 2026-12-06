using Shared.Domain.Exceptions;
using Social.Application.Experiences;

namespace Social.Application.ExperienceReading;

public sealed class ExperienceReadingQueries
{
    private readonly IExperienceReadRepository _experienceReadRepository;

    public ExperienceReadingQueries(IExperienceReadRepository experienceReadRepository)
    {
        _experienceReadRepository = experienceReadRepository;
    }

    public async Task<ExperienceDto> GetExperienceAsync(Guid id)
    {
        var experience = await _experienceReadRepository.GetByIdAsync(id);
        if (experience is null)
        {
            throw new NotFoundException($"Experience {id} does not exist.");
        }
        return experience;
    }
}
