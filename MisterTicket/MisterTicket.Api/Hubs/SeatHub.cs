using Microsoft.AspNetCore.SignalR;

namespace MisterTicket.Api.Hubs
{
    public class SeatHub : Hub
    {
        public async Task JoinEvent(int eventId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId,"event-" + eventId);
        }
    }
}
