using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace WEBAPI_Configuration_Demo_2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigDemoController : ControllerBase
    {
        private readonly AppSettings _appSettings;
        public ConfigDemoController(IOptions<AppSettings> appSettings)
        {
            _appSettings = appSettings.Value;
        }
        [HttpGet("settings")]

        public IActionResult GetSettings()
        {
            return Ok(_appSettings);
        }
    }
}
