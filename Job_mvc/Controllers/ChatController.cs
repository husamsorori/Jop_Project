using Microsoft.AspNetCore.Mvc;

public class ChatController : Controller
{
    private readonly FirebaseChatService _chatService;

    public ChatController(FirebaseChatService chatService)
    {
        _chatService = chatService;
    }

    public async Task<IActionResult> Index(string chatId, string readerId)
    {
        // Extract searcherId and companyId from chatId
        var ids = chatId.Split('_');
        var searcherId = ids[0];
        var companyId = ids[1];

        // Create chat if it doesn't exist
        bool isCompany = readerId == companyId;
        await _chatService.CreateChat(searcherId, companyId,
            companyIsConect: isCompany,
            searcherIsConect: !isCompany);

        var messages = await _chatService.GetMessages(chatId);
        ViewBag.ChatId = chatId;
        ViewBag.ReaderId = readerId;
        return View(messages);
    }

    public async Task<IActionResult> CompanyChats(int companyId)
    {
        try
        {
            if (companyId <= 0)
            {
                // Get company ID from session if not provided
                companyId = HttpContext.Session.GetInt32("UserID") ?? 0;
                if (companyId <= 0)
                {
                    return RedirectToAction("Login", "User");
                }
            }

            Console.WriteLine($"CompanyChats action called with companyId: {companyId}");

            var chats = await _chatService.GetChatsByCompanyId(companyId.ToString());
            Console.WriteLine($"Retrieved {chats.Count} chats for company {companyId}");

            ViewBag.CompanyId = companyId.ToString();

            if (!chats.Any())
            {
                Console.WriteLine("No chats found for the company");
            }
            else
            {
                foreach (var chat in chats)
                {
                    Console.WriteLine($"Chat found - ID: {chat.ChatId}, Searcher: {chat.Searcher?.FullName ?? "Unknown"}, Messages: {chat.Messages?.Count ?? 0}");
                }
            }

            return View(chats);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in CompanyChats: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            return View(new List<ChatModel>());
        }
    }

    public async Task<IActionResult> SearcherChats(string searcherId)
    {
        var chats = await _chatService.GetChatsBySearcherId(searcherId);
        ViewBag.SearcherId = searcherId;
        return View(chats);
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage(string chatId, string text, string senderId, string readerId)
    {
        try
        {
            Console.WriteLine($"ChatController: Received message - ChatId: {chatId}, Text: {text}, SenderId: {senderId}, ReaderId: {readerId}");

            var message = new MessageModel
            {
                Text = text,
                SenderId = senderId,
                Timestamp = DateTime.Now,
                SendNotification = false
            };

            Console.WriteLine("ChatController: Calling FirebaseChatService.SendMessage");
            await _chatService.SendMessage(chatId, message, readerId);
            Console.WriteLine("ChatController: Message sent successfully");

            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ChatController: Error sending message - {ex.Message}");
            return Json(new { success = false, error = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> MarkAsRead(string chatId, string messageId, string readerId)
    {
        await _chatService.MarkAsRead(chatId, messageId, readerId);
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> CreateChat(string searcherId, string companyId, bool companyIsConect, bool searcherIsConect)
    {
        await _chatService.CreateChat(searcherId, companyId, companyIsConect, searcherIsConect);
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> UpdateConnectionStatus(string chatId, bool isCompany, bool isConnected)
    {
        await _chatService.UpdateConnectionStatus(chatId, isCompany, isConnected);
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> InitializeChat(string chatId, int searcherId, int companyId)
    {
        try
        {
            Console.WriteLine($"Initializing chat - ChatId: {chatId}, SearcherId: {searcherId}, CompanyId: {companyId}");
            await _chatService.CreateChat(searcherId.ToString(), companyId.ToString(), false, false);
            return Json(new { success = true, chatId = $"{searcherId}_{companyId}" });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing chat: {ex.Message}");
            return Json(new { success = false, error = ex.Message });
        }
    }
}