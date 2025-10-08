using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi_CollectionCrud.Models;
using WebApi_CollectionCrud.Repositories;

namespace WebApi_CollectionCrud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        public static IProductRepo _MyRepo;
        public ProductsController(IProductRepo productRepo) {
            _MyRepo = productRepo;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_MyRepo.DisplayAllProducts());
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            return Ok(_MyRepo.DisplayProductById(id));
        }
        [HttpPost]
        public IActionResult AddProduct([FromBody] Product product)
        {
            _MyRepo.AddNewProduct(product);
            return CreatedAtAction(nameof(Get), new {id=product.Id},product);
        }
    }
}
