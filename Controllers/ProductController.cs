using Microsoft.AspNetCore.Mvc;
using MVC_Sesssion_01.Models;
namespace MVC_Sesssion_01.Controllers
{
    [Route("test")]
    public class ProductController : Controller
    {

        [HttpGet]
        public IActionResult GetById([FromQuery]int id , [FromQuery(Name ="id2")] int otherId)
        {
            return View();
        }

        [HttpGet]
        public IActionResult Search (ProductFilter filter)
        {
            return View();
        }



        [HttpGet]
        public IActionResult Search(int id)
        {
            return View();
        }

        [HttpGet("json")]
        public IActionResult JsonAction()
        {
            return Json("Hello From Json Action");
        }

        [HttpGet("ProductCode/{code}")]
        public IActionResult GetproductByCode(int code)
        {
            return Json(new Product { Id = code, Name = "laptop" });
        }

        //Action
        [HttpGet]//Default
        //GEt-> BaseUrl/ Product/ Testaction
        //Master page
        //[NonAction]
        public ViewResult Index()
        {
            return View();
        }

        public JsonResult GetProducts()
        {
            var products = new List<Product>()
            {
                new Product{Id=10,Name="Laptop"},
                new Product{Id=20,Name="Mobile"}
            };
            return Json(products);

        }

        public IActionResult GetProductById(int id)
        {
            if (id < 0)
            {
                return BadRequest();
            }
            else if (id == 0)
            {
                return RedirectToAction(nameof(Index));
            }
            else if (id < 10)
            {
                return NotFound();
            }
            else
            {
                return Json(new Product() { Id = id, Name = "laptop" });
            }
        }

        [HttpGet]
        public IActionResult RedirectToLink()
        {
            return Redirect("https://rapidkeyz.com/shop?category=ai-tools");
        }

        public IActionResult FileAction()
        {
            var fileBytes = System.IO.File.ReadAllBytes("wwwroot/files/========.pdf");
            return File(fileBytes, "application/pdf","TestFile.pdf");
        }



    }
}
