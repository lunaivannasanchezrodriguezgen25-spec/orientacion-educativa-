using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[Route("docentes")]
public class DocentesController : Controller
{
    [Route("")]
    [Route("index")]
    public IActionResult Index()
    {
        return View();
    }
}
