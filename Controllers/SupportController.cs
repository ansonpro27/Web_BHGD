using Microsoft.AspNetCore.Mvc;
using Web_BHGD.Models;

[Area("Admin")]
public class SupportController : Controller
{
    private readonly ApplicationDbContext _db;

    public SupportController(ApplicationDbContext db)
    {
        _db = db;
    }

    // ✅ THÊM ACTION NÀY
    public IActionResult Index()
    {
        var conversations = _db.ChatMessages
            .Where(x => x.UserId != null)
            .GroupBy(x => x.UserId)
            .Select(g => new Web_BHGD.Areas.Admin.Models.ChatSummary
            {
                UserId = g.Key,
                LastMessage = g.OrderByDescending(x => x.CreatedAt).First().Message,
                LastTime = g.Max(x => x.CreatedAt)
            })
            .OrderByDescending(x => x.LastTime)
            .ToList();

        return View(conversations);
    }

    public IActionResult Chat(string userId)
    {
        ViewBag.UserId = userId;

        var messages = _db.ChatMessages
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.CreatedAt)
            .ToList();

        return View(messages);
    }

    [HttpGet]
    public IActionResult GetMessages(string userId)
    {
        var list = _db.ChatMessages
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.CreatedAt)
            .Select(x => new {
                message = x.Message,
                isAdmin = x.IsAdmin
            })
            .ToList();

        return Json(list);
    }

    [HttpPost]
    public IActionResult SendMessage(string userId, string message, bool isAdmin)
    {
        var chat = new ChatMessage
        {
            UserId = userId,
            Message = message,
            IsAdmin = isAdmin,
            CreatedAt = DateTime.Now
        };

        _db.ChatMessages.Add(chat);
        _db.SaveChanges();

        return Ok();
    }
}