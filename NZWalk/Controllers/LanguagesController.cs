using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NZWalk.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanguagesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllLanguages()
        {
            String[] languages = new string[] { "java", "C#", "javaScript", "python" };
            return Ok(languages);
        }
    }
}
