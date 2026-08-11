using EmployeeManagement.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Mvc.Controllers
{
    public class SupportController : Controller
    {
        private readonly ISupportChatService _chatService;

        public SupportController(ISupportChatService chatService)
        {
            _chatService = chatService;
        }

        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("ChatSessionId")))
            {
                HttpContext.Session.SetString("ChatSessionId", Guid.NewGuid().ToString());
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return Json(new { reply = "Please enter a message." });
            }

            var sessionId = HttpContext.Session.GetString("ChatSessionId") ?? Guid.NewGuid().ToString();

            var reply = await _chatService.SendMessageAsync(message, sessionId);

            return Json(new { reply });
        }
    }
}