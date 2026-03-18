using Microsoft.AspNetCore.Mvc;
using Web_BHGD.Services;

namespace Web_BHGD.Controllers
{
    [ApiController]
    [Route("api/ai")]
    public class AiController : ControllerBase
    {
        private readonly AiService _ai;

        public AiController(AiService ai)
        {
            _ai = ai;
        }

        // GET: /api/ai/chat?q=hello
        [HttpGet("chat")]
        public async Task<IActionResult> TestAi(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return BadRequest("Thiếu câu hỏi");

            var result = await _ai.AskAsync(q);
            return Ok(result);
        }
    }
}
