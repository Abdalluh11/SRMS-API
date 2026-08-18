
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace SRMS.Api.AppHub
{
    [Authorize]
    public class KitchenHub : Hub
    {
            public async Task JoinKitchenDepartment(string departmentId)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"department-{departmentId}");
            }

            public async Task JoinAllKitchen()
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "all-kitchen");
            }

            public async Task LeaveGroup(string groupName)
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            }
        }
    }
