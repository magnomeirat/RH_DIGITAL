using Microsoft.AspNetCore.Mvc;

namespace API_RH_DIGITAL.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet("/")]
        public IActionResult Index()
        {
            return Ok("Ok");
        }
    }
}
