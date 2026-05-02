using Microsoft.AspNetCore.Mvc;

namespace Hostel_Accomodation_System.Controller;
[ApiController]
[Route("[controller]/[action]")]
public class TestController:ControllerBase
{
    [HttpGet]
    public IActionResult GetAllTest()
    {
        return Ok("Hostel Accomodation System API");
    }
}