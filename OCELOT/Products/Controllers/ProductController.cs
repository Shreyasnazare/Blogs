using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Invoice.Controllers
{
    [ApiController]
    [Route("api/product")]
    public class ProductController : Controller
    {

        static List<Product> Products = new List<Product> { 
            new Product{Id =1,ProductName = "IPhone" , Category = "Mobile" ,Price = 500 },
            new Product{Id =2,ProductName = "PlayStation" , Category = "Console" ,Price = 300 },
            new Product{Id =3,ProductName = "Fridge" , Category = "Appliance" ,Price = 400 }
        };

        // GET: ProductController
        [HttpGet("GetProducts")]
        public async Task<ActionResult<List<Product>>> GetProducts()
        {
            return Ok(Products);
        }

        // GET: ProductController/Details/5
        [HttpPost("GetById")]
        public ActionResult<Product> GetById([FromBody] int id)
        {
            return Ok(Products.Where(x => x.Id == id).FirstOrDefault());

        }

        // GET: ProductController/Create
        [HttpPost("CreateProduct")]
        public ActionResult CreateProduct(Product oReq)
        {
           Products.Add( new Product { Id = ( Products.Any() ? Products.Max(x=> x.Id) + 1 : 1), ProductName = oReq.ProductName, Category = oReq.Category, Price = oReq.Price });
            return Ok();
        }

        // POST: ProductController/Create
        [HttpPost("DeleteById")]
        public ActionResult DeleteById([FromBody] int id)
        {
            try
            {
                Products.RemoveAll(x => x.Id == id);
                return Ok();

            }
            catch
            {
                return View();
            }
        }

    

       
    }
}
