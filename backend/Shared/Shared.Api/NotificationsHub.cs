using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Shared.Api;

[Authorize(Roles = "explorer, administrator")]
public sealed class NotificationsHub : Hub;
