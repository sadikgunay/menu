using Microsoft.AspNetCore.SignalR;

namespace Infrastructure.SignalR;

public class OrderHub : Hub
{
    // Kitchen screens join this group to receive live new orders
    public async Task JoinKitchenGroup(string tenantId)
    {
        var groupName = $"kitchen-{tenantId}";
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
    }

    // Customer table devices join this group to receive status updates for their table
    public async Task JoinTableGroup(string tenantId, string tableId)
    {
        var groupName = $"table-{tenantId}-{tableId}";
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
    }

    public async Task LeaveKitchenGroup(string tenantId)
    {
        var groupName = $"kitchen-{tenantId}";
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
    }

    public async Task LeaveTableGroup(string tenantId, string tableId)
    {
        var groupName = $"table-{tenantId}-{tableId}";
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
    }
}
