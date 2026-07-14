using Microsoft.AspNetCore.Mvc;


namespace MyWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        

        [HttpGet("test")]
        public IActionResult data()
        {
            return Ok("Sandeep Learning Design Pattern .training never ends");
        }
    }
}
