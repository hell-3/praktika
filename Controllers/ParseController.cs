using Microsoft.AspNetCore.Mvc;
using OddsParser.Services;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace OddsParser.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParseController : ControllerBase
    {
        private readonly IParserService _parserService;

        public ParseController(IParserService parserService)
        {
            _parserService = parserService;
        }

        [HttpPost("parse")]
        public async Task<IActionResult> Parse([FromBody] string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return BadRequest("JSON content is empty.");

            await _parserService.ParseJsonAsync(json);
            return Ok("Parsing completed. Check errors table for issues.");
        }
    }
}