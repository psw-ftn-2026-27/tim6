using Microsoft.AspNetCore.Identity;
using Shared.Application.EmailSending;

namespace Identity.Core;

public sealed class RecipientAddressLookup : IRecipientAddressLookup
{
    private readonly UserManager<ApplicationUser> _userManager;

    public RecipientAddressLookup(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<string?> FindAddressAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user?.Email;
    }
}
