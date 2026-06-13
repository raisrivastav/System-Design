using Microsoft.AspNetCore.Mvc;
using System_Design.CreationalPatterns.Singleton.Interface;

namespace System_Design.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SingletonController : ControllerBase
    {
        private readonly ISingletonService _singletonService;

        public SingletonController(ISingletonService singletonService)
        {
            _singletonService = singletonService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                InstanceId = _singletonService.GetRequestId()
            });
        }
    }
}
