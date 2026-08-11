namespace EmployeeManagement.Mvc.Services
{
    public interface ISupportChatService
    {
        Task<string> SendMessageAsync(string message, string sessionId);
    }
}