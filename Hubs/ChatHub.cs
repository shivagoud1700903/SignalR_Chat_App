using Microsoft.AspNetCore.SignalR;

namespace SignalR_Chat_App.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            // Broadcast message to all connected clients
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}

