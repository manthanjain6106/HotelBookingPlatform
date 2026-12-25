
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult CheckStatus()
        {
            return Ok(new
            {
                success = true,
                message = "Hotel Booking API is running!",
                application = "Hotel Booking Platform"
            });
        }
    }
}
