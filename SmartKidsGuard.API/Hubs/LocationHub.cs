using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using System.Security.Claims;

namespace SmartKidsGuard.API.Hubs
{
    [Authorize]
    public class LocationHub : Hub
    {
        private readonly IChildService _childService;

        public LocationHub(IChildService childService)
        {
            _childService = childService;
        }

        public async Task JoinChildGroup(int childId)
        {
            var parentId = Context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(parentId))
                throw new HubException("Unauthorized");

            var check = await _childService.CheckAuthorizationAsync(childId, parentId);

            if (!check)
                throw new HubException("Unauthorized access");

            await Groups.AddToGroupAsync(Context.ConnectionId, childId.ToString());
        }
    }
}
