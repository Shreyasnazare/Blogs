using Microsoft.AspNetCore.Mvc;
using RedisCache.Model;
using RedisCache.Service;

namespace RedisCache.Controllers
{
    public class CacheController : Controller
    {
        private readonly IRedisService _redisService;
        public CacheController(IRedisService redisService) {
            _redisService = redisService;
        }

        [HttpPost("SetCache")]
        public async Task<IActionResult> SetCache(SetCacheReq oReq)
        {
           var result = await _redisService.SetAsync(oReq.key,oReq.value , TimeSpan.FromMinutes(5));

            if (!result)
                return StatusCode(500, "Failed to set cache");

            return Ok("Cache set successfully");
        }

        [HttpPost("GetCache")]
        public async Task<IActionResult> GetCahce(GetCacheReq oReq)
        {
            return View();
        }
    }
}
