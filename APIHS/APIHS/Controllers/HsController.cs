using APIHS.Models;
using APIHS.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace APIHS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HsController : ControllerBase
    {
        private readonly ProductRepository _repository;

        public HsController(ProductRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Product>> Get()
        {
            try
            {
                var products = _repository.GetAllProducts();
                return Ok(products);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
