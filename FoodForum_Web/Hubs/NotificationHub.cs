using BusinessObject.Models.Enum;
using FoodForum_Web.Utils;
using Microsoft.AspNetCore.SignalR;

namespace FoodForum_Web.Hubs
{
    public class NotificationHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            // Get the client identifier from the query parameters or wherever it's coming from.
            var user = ViewUtils.GetSessionUser(Context.GetHttpContext());
            if (user == null)
            {
                return;
            }
            if(user.Role == Role.Admin)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, Role.Admin.ToString());
            }
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{user.UserId}");
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            // Execute custom logic when a client disconnects
            // For example, remove the client from a list of connected clients

            // Access client information from Context
            var user = ViewUtils.GetSessionUser(Context.GetHttpContext());
            if (user == null)
            {
                return;
            }
            if (user.Role == Role.Admin)
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, Role.Admin.ToString());
            }
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user-{user.UserId}");
        }
    }
}
