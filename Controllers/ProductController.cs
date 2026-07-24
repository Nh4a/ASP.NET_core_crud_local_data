using api2_sql_server.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace api2_sql_server.Controllers
{
    [Route("api/products")]
    public class ProductController : Controller
    {
        public readonly AppDbContext _Context;
        public readonly IWebHostEnvironment _Environment;

        public ProductController( AppDbContext context, IWebHostEnvironment environment )
        {
            _Context = context;
            _Environment = environment;
        }

        [HttpGet]

        public async Task<IActionResult> get()
        {

            var product_list = await _Context.Products.ToListAsync();

            return Ok(product_list);
        }

    }
}
