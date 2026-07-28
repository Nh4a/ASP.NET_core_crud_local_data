using api2_sql_server.Data;
using api2_sql_server.dto.request;
using api2_sql_server.Helpers;
using api2_sql_server.models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace api2_sql_server.Controllers
{
    [Route("api/products")]
    public class ProductController : Controller
    {
        public readonly AppDbContext _Context;
        public readonly IWebHostEnvironment _env;

        public ProductController( AppDbContext context, IWebHostEnvironment environment )
        {
            _Context = context;
            _env = environment;
        }

        [HttpGet]

        public async Task<IActionResult> get()
        {

            var product_list = await _Context.Products.ToListAsync();

            return Ok(product_list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getByID(int id)
        {

            var product = await _Context.Products.FindAsync(id);
            if(product == null)
            {
                return NotFound("Product not found");
            }
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> create([FromForm] ProductRequest dto)
        {

            Product p = new Product();
            p.Name = dto.Name;
            p.Description = dto.Description;
            p.Price = dto.Price;
            p.Stock = dto.Stock;
            p.ImageUrl = await Image.Upload(dto, _env);

            _Context.Products.Add(p);
            _Context.SaveChanges();


            return CreatedAtAction(nameof(get), p);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> update(int id, [FromForm] ProductRequest dto)
        {

            var product = await _Context.Products.FindAsync(id);
            if(product == null)
            {
                return NotFound("Product not found!");
            }
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Stock = dto.Stock;
            product.ImageUrl = await Image.Upload(dto, _env);
            _Context.SaveChanges();
                
            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> delete (int id)
        {
            var pro = await _Context.Products.FindAsync(id);
            if (pro == null)
                return NotFound("Product not found");

            return Ok(new {message = "Delete success full"});
        }
    }
}
