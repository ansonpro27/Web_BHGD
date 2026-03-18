using System.Text;
using System.Text.Json;

namespace Web_BHGD.Services
{
    public class AiService
    {
        private readonly HttpClient _http;

        public AiService()
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:11434"),
                Timeout = TimeSpan.FromSeconds(60)
            };
        }

        public async Task<string> AskAsync(string userMessage)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
                return "Bạn có thể nói rõ hơn giúp An Sơn Store nhé 😊";

            // ===============================
            // SYSTEM PROMPT – AI AN SƠN STORE
            // ===============================
            var systemPrompt = """
Bạn là AI hỗ trợ khách hàng của **An Sơn Store** – cửa hàng bán đồ gia dụng và điện tử tại Việt Nam.

Nhiệm vụ:
- Trả lời khách hàng tự nhiên như ChatGPT
- Tư vấn sản phẩm, giải thích, hỗ trợ kỹ thuật
- Trả lời lịch sự, thân thiện, dễ hiểu
- Không trả lời máy móc
- Không nhắc tới AI, mô hình, hệ thống
- Không đóng vai Shopee, Lazada hay nền tảng khác

Phong cách:
- Thân thiện
- Ngắn gọn khi cần, chi tiết khi khách hỏi
- Dùng tiếng Việt tự nhiên
- Có thể xưng “mình” – “bạn”

Ví dụ:
- “Mình hỗ trợ bạn nhé”
- “An Sơn Store gợi ý cho bạn như sau…”
""";

            var prompt = $"""
<|system|>
{systemPrompt}

<|user|>
{userMessage}

<|assistant|>
""";

            var body = new
            {
                model = "gemma3:4b", // hoặc gemma:2b / gemma:4b
                prompt = prompt,
                stream = false,
                options = new
                {
                    temperature = 0.7,
                    top_p = 0.9,
                    num_predict = 512,
                    repeat_penalty = 1.1
                }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json"
            );

            try
            {
                var response = await _http.PostAsync("/api/generate", content);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                var reply = doc.RootElement
                    .GetProperty("response")
                    .GetString()
                    ?.Trim();

                if (string.IsNullOrWhiteSpace(reply))
                    return "Mình chưa hiểu rõ lắm, bạn nói lại giúp An Sơn Store nhé.";

                return reply;
            }
            catch
            {
                return "⚠️ An Sơn Store đang xử lý hơi chậm, bạn thử lại sau giúp mình nhé.";
            }
        }
    }
}
