using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Web_BHGD.Models;

public class ChatHub : Hub
{
    private readonly ApplicationDbContext _db;

    public ChatHub(ApplicationDbContext db)
    {
        _db = db;
    }

    public override async Task OnConnectedAsync()
    {
        var http = Context.GetHttpContext();
        var userId = http?.Request.Query["userId"].ToString();

        if (string.IsNullOrEmpty(userId))
            return;

        await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        await base.OnConnectedAsync();
    }

    public async Task Send(string userId, string userName, string message, bool isAdmin)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(message))
            return;

        var msg = new ChatMessage
        {
            UserId = userId,
            UserName = userName,
            Message = message,
            IsAdmin = isAdmin,
            CreatedAt = DateTime.Now
        };

        _db.ChatMessages.Add(msg);
        await _db.SaveChangesAsync();

        await Clients.Group(userId)
            .SendAsync("addNewMessage", userName, message, isAdmin);
    }

    public async Task LoadHistory(string userId)
    {
        var history = await _db.ChatMessages
            .Where(m => m.UserId == userId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();

        await Clients.Caller.SendAsync("loadChatHistory", history);
    }
}
