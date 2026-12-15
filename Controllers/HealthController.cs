using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace steam_library_tracker_brandon_langehennig2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]

        public ActionResult ApiHealth()
        {
            return Ok("API is running");
        }
    }
}