using Microsoft.AspNetCore.Mvc;
using Web_BHGD.Services;

namespace Web_BHGD.Controllers
{
    [ApiController]
    [Route("api")]
    public class TestController : ControllerBase
    {
        private readonly AiService _ai;

        public TestController(AiService ai)
        {
            _ai = ai;
        }

        [HttpGet("test-ai")]
        public async Task<IActionResult> TestAi([FromQuery] string q)
        {
            var reply = await _ai.AskAsync(q);
            return Ok(reply);
        }
    }
}