using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TokenAuth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HomeController : ControllerBase
    {

        public HomeController()
        {
                
        }

        [HttpPost("Get")]
        public IActionResult Get() {
            return Ok("Hello");
        }
    }
}
