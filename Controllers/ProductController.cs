using System.Data.Common;
using api_1.models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api_1.Controllers
{
    [Route("api/product")]
    [ApiController]

    public class ProductController : Controller
    {
        private List<Product> pList = db.DB.productList;
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(pList);
        }

        [HttpGet("id")]
        public IActionResult GetById(int id)
        {
            var product = pList.FirstOrDefault(item => item.Id == id);
            if(product == null)
            {
                return NotFound("Product not found!!");
            }

            return Ok(product);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Product newProduct)
        {

            int newId = pList.Count > 0 ? pList.Max(p => p.Id)+1 : 1;
            newProduct.Id = newId;
            pList.Add(newProduct);

            return CreatedAtAction(nameof(Get), pList);
        }

        [HttpPut("id")]
        public IActionResult update(int id, [FromBody] Product updateProduct)
        {
            var _product = pList.FirstOrDefault(item => item.Id == id);
            if(_product == null)
            {
                return NotFound("Product not found!!");
            }
            else
            {
                _product.Name = updateProduct.Name;
                _product.Price = updateProduct.Price;
                _product.Qty = updateProduct.Qty;
                return Ok(_product);
            }
        }

        [HttpDelete("id")]
        public IActionResult Delete(int id)
        {
            var product = pList.FirstOrDefault(item => item.Id == id);
            if (product == null)
            {
                return NotFound("product not found!!");
            }
            else
            {
                pList.Remove(product);
                return Ok(new { message = "delete Successful..." });
            }
        }
    }
}
