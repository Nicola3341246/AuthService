using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        [HttpGet]
        [Route("authenticate")]
        public async Task<IActionResult> Login([FromQuery] string userId, [FromQuery] string password, [FromQuery] string[] scopes)
        {
            return Ok("Test");
        }
    }
}
