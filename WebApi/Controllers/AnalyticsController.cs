using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using XpressLearn.Core.Interfaces;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _service;
        public AnalyticsController(IAnalyticsService service) => _service = service;

        [HttpGet("leaderboard")]
        public async Task<IActionResult> GetLeaderboard()
            => Ok(await _service.GetLeaderboardAsync());

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
            => Ok(await _service.GetStatsAsync());
    }

}
