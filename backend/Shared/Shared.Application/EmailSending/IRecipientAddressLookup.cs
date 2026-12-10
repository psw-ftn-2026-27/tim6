namespace Shared.Application.EmailSending;

// Implemented in the Identity project, so Shared finds a recipient's address without knowing Identity.
public interface IRecipientAddressLookup
{
    Task<string?> FindAddressAsync(Guid userId);
}
