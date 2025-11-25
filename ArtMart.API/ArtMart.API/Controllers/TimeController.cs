using ArtMart.Application.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace ArtMart.API.Controllers
{
    [Route("api/[controller]")]
    public class TimeController : ControllerBase
    {
        [HttpGet("check")]
        public IActionResult CheckTime()
        {
            var now = DateTime.Now;
            var utcNow = DateTime.UtcNow;
            var helperUtcNow = DateTimeHelper.UtcNow;
            
            return Ok(new
            {
                SystemLocalTime = now.ToString("yyyy-MM-dd HH:mm:ss"),
                SystemUtcTime = utcNow.ToString("yyyy-MM-dd HH:mm:ss"),
                DateTimeHelperUtc = helperUtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
                TimeZoneOffset = TimeZoneInfo.Local.GetUtcOffset(now).ToString(),
                TimeZoneName = TimeZoneInfo.Local.DisplayName,
                AuctionStart = "2025-11-09 22:30:00 UTC",
                AuctionEnd = "2025-11-09 23:30:00 UTC",
                TimeUntilStart = DateTime.Parse("2025-11-09T22:30:00Z") - utcNow,
                TimeUntilEnd = DateTime.Parse("2025-11-09T23:30:00Z") - utcNow
            });
        }
    }
}