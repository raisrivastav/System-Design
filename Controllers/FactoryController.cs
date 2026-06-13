using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System_Design.CreationalPatterns.Factory.Interfaces;

namespace System_Design.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FactoryController : ControllerBase
    {
        private IVehicleFactory _vehicleFactory;

        public FactoryController(IVehicleFactory vehicleFactory)
        {
            _vehicleFactory = vehicleFactory;
        }

        [HttpGet("{type}")]
        public IActionResult Get(string type)
        {
            var vehicle = _vehicleFactory.CreateVechile(type);

            return Ok(vehicle.Drive());
        }
    }
}
