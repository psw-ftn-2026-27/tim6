using Games.Domain.SpotBankEntries;

namespace Games.Application.SpotBankEntries;

public interface ISpotBankEntryRepository
{
    void Add(SpotBankEntry entry);
}
