using Firebase.Database;
using Firebase.Database.Query;
using System.Net.Http.Json;

public class FirebaseChatService
{
    private readonly FirebaseClient _firebaseClient;

    public FirebaseChatService()
    {
        _firebaseClient = new FirebaseClient(
            "https://jop-project-6e8d3-default-rtdb.firebaseio.com/",
            new FirebaseOptions
            {
                AuthTokenAsyncFactory = () => Task.FromResult("PefxHl8LM0MNwNdnT0QExmO8R6fDhfALkRciuZ2K")
            });
    }

    public async Task<List<MessageModel>> GetMessages(string chatId)
    {
        var messages = await _firebaseClient
            .Child($"chats/{chatId}/messages")
            .OrderByKey()
            .LimitToLast(100)
            .OnceAsync<MessageModel>();

        return messages.Select(m => m.Object).OrderBy(m => m.Timestamp).ToList();
    }

    public async Task SendMessage(string chatId, MessageModel message, string readerId)
    {
        try
        {
            Console.WriteLine($"FirebaseChatService: Starting to send message - ChatId: {chatId}");

            // Create message data with the exact structure
            var messageData = new
            {
                text = message.Text,
                senderId = message.SenderId,
                timestamp = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.ffffff"),
                isRead = new Dictionary<string, bool>
                {
                    { $"{readerId}-{readerId}", false }
                },
                sendNotification = false
            };

            Console.WriteLine($"FirebaseChatService: Message data prepared - Text: {message.Text}");

            // Use PostAsync to generate a unique key automatically
            var result = await _firebaseClient
                .Child($"chats/{chatId}/messages")
                .PostAsync(messageData);

            Console.WriteLine($"FirebaseChatService: Message sent successfully - Key: {result.Key}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"FirebaseChatService: Error sending message - {ex.Message}");
            throw new Exception($"Failed to send message: {ex.Message}");
        }
    }

    public async Task MarkAsRead(string chatId, string messageId, string readerId)
    {
        await _firebaseClient
            .Child($"chats/{chatId}/messages/{messageId}/isRead/{readerId}-{readerId}")
            .PutAsync(true);
    }

    public async Task UpdateConnectionStatus(string chatId, bool isCompany, bool isConnected)
    {
        var field = isCompany ? "companyIsConect" : "searcherIsConect";
        await _firebaseClient
            .Child($"chats/{chatId}/{field}")
            .PutAsync(isConnected);
    }

    public async Task CreateChat(string searcherId, string companyId, bool companyIsConect, bool searcherIsConect)
    {
        string chatId = $"{searcherId}_{companyId}";

        // Check if chat exists
        var chatSnapshot = await _firebaseClient
            .Child($"chats/{chatId}")
            .OnceSingleAsync<object>();

        if (chatSnapshot == null)
        {
            // Chat doesn't exist, create it with the exact structure
            await _firebaseClient
                .Child($"chats/{chatId}")
                .PutAsync(new
                {
                    companyId = companyId,
                    companyIsConect = companyIsConect,
                    searcherId = searcherId,
                    searcherIsConect = searcherIsConect
                });

            // Create messages node separately
            await _firebaseClient
                .Child($"chats/{chatId}/messages")
                .PutAsync(new object());
        }
        else
        {
            // Chat exists, update connection status
            if (companyIsConect)
            {
                await _firebaseClient
                    .Child($"chats/{chatId}/companyIsConect")
                    .PutAsync(true);
            }
            else if (searcherIsConect)
            {
                await _firebaseClient
                    .Child($"chats/{chatId}/searcherIsConect")
                    .PutAsync(true);
            }
        }
    }

    public async Task<List<ChatModel>> GetChatsBySearcherId(string searcherId)
    {
        var chats = await _firebaseClient
            .Child("chats")
            .OrderBy("searcherId")
            .EqualTo(searcherId)
            .OnceAsync<ChatModel>();

        var chatList = chats.Select(c => c.Object).ToList();

        // Fetch company information for each chat
        foreach (var chat in chatList)
        {
            var companySnapshot = await _firebaseClient
                .Child($"companies/{chat.CompanyId}")
                .OnceAsync<CompanyModel>();

            if (companySnapshot.Any())
            {
                chat.Company = companySnapshot.First().Object;
            }
        }

        return chatList;
    }

    public async Task<List<ChatModel>> GetChatsByCompanyId(string companyId)
    {
        try
        {
            Console.WriteLine($"Fetching chats for company ID: {companyId}");

            // Get all chats first
            var allChats = await _firebaseClient
                .Child("chats")
                .OnceAsync<Dictionary<string, object>>();

            Console.WriteLine($"Retrieved {allChats.Count()} total chats");

            // Filter chats manually
            var chatList = allChats
                .Where(c => c.Object.ContainsKey("companyId") &&
                           c.Object["companyId"].ToString() == companyId)
                .Select(c => new ChatModel
                {
                    ChatId = c.Key,
                    CompanyId = c.Object["companyId"]?.ToString(),
                    SearcherId = c.Object["searcherId"]?.ToString(),
                    CompanyIsConect = c.Object.ContainsKey("companyIsConect") &&
                                     Convert.ToBoolean(c.Object["companyIsConect"]),
                    SearcherIsConect = c.Object.ContainsKey("searcherIsConect") &&
                                     Convert.ToBoolean(c.Object["searcherIsConect"])
                })
                .ToList();

            Console.WriteLine($"Filtered {chatList.Count} chats for company {companyId}");

            // Fetch messages for each chat
            foreach (var chat in chatList)
            {
                try
                {
                    Console.WriteLine($"Processing chat {chat.ChatId}");

                    // Get messages
                    var messagesSnapshot = await _firebaseClient
                        .Child($"chats/{chat.ChatId}/messages")
                        .OnceAsync<Dictionary<string, object>>();

                    chat.Messages = messagesSnapshot
                        .Select(m => new MessageModel
                        {
                            MessageId = m.Key,
                            Text = m.Object["text"]?.ToString(),
                            SenderId = m.Object["senderId"]?.ToString(),
                            Timestamp = DateTime.Parse(m.Object["timestamp"]?.ToString() ?? DateTime.Now.ToString()),
                            IsRead = m.Object.ContainsKey("isRead") ?
                                    (Dictionary<string, bool>)m.Object["isRead"] :
                                    new Dictionary<string, bool>(),
                            SendNotification = m.Object.ContainsKey("sendNotification") &&
                                             Convert.ToBoolean(m.Object["sendNotification"])
                        })
                        .ToList();

                    Console.WriteLine($"Retrieved {chat.Messages.Count} messages for chat {chat.ChatId}");

                    // Get searcher info from API
                    using (var httpClient = new HttpClient())
                    {
                        try
                        {
                            var searcherResponse = await httpClient.GetAsync($"https://localhost:7201/api/Searchers/{chat.SearcherId}");
                            if (searcherResponse.IsSuccessStatusCode)
                            {
                                var searcher = await searcherResponse.Content.ReadFromJsonAsync<SearcherModel>();
                                chat.Searcher = searcher;
                                Console.WriteLine($"Found searcher info from API for {chat.SearcherId}: {chat.Searcher.FullName}");
                            }
                            else
                            {
                                Console.WriteLine($"Failed to get searcher info from API for ID: {chat.SearcherId}");
                                chat.Searcher = new SearcherModel
                                {
                                    Id = chat.SearcherId,
                                    Full_name = "مستخدم غير معروف",
                                    Img = null,
                                    Email = null,
                                    Phone = null,
                                    Location = null,
                                    Special = null
                                };
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error fetching searcher info from API: {ex.Message}");
                            chat.Searcher = new SearcherModel
                            {
                                Id = chat.SearcherId,
                                Full_name = "مستخدم غير معروف",
                                Img = null,
                                Email = null,
                                Phone = null,
                                Location = null,
                                Special = null
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing chat {chat.ChatId}: {ex.Message}");
                }
            }

            return chatList;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetChatsByCompanyId: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }

    public async Task MarkAsReadSendNotification(string chatId, string messageId)
    {
        await _firebaseClient
            .Child($"chats/{chatId}/messages/{messageId}/sendNotification")
            .PutAsync(true);
    }
}

public class ChatModel
{
    public string ChatId { get; set; }
    public string SearcherId { get; set; }
    public string CompanyId { get; set; }
    public bool SearcherIsConect { get; set; }
    public bool CompanyIsConect { get; set; }
    public List<MessageModel> Messages { get; set; }
    public SearcherModel Searcher { get; set; }
    public CompanyModel Company { get; set; }
}

public class SearcherModel
{
    public string Id { get; set; }
    public string Full_name { get; set; }
    public string Img { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Location { get; set; }
    public string Special { get; set; }

    // Property to maintain compatibility with the view
    public string FullName => Full_name;
    public string ImageUrl => Img;
}

public class CompanyModel
{
    public string Id { get; set; }
    public string NameCompany { get; set; }
    public string ImageUrl { get; set; }
}

public class MessageModel
{
    public string MessageId { get; set; }
    public string SenderId { get; set; }
    public string Text { get; set; }
    public DateTime Timestamp { get; set; }
    public Dictionary<string, bool> IsRead { get; set; }
    public bool SendNotification { get; set; }
}