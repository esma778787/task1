using Microsoft.AspNetCore.Mvc;
using ProjectApp.Models;
using ProjectApp.Services;

namespace ProjectApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _service;
        public ProductsController(ProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_service.GetAll());

        [HttpPost]
        public IActionResult Post(Product p)
        {
            _service.Add(p);
            return Ok(p);
        }
    }
}
