using Microsoft.AspNetCore.Mvc;


namespace WebApplicationAPI.Controllers
{
    [ApiController]
    [Route("/api/sayHello")]
    public class GreetController : Controller
    {

        [HttpGet]
        public String Hello()
        {
            return "Hello World!";
        }

        [HttpGet] 
        [Route("{name}")]
        public String SayHelloForUser(string name)
        {
            return $"Hello {name}!";
        }
    }
}
