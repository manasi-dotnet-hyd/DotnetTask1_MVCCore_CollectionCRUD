using DotnetTask1_MVCCore_CollectionCRUD.Models;
using DotnetTask1_MVCCore_CollectionCRUD.Repository;
using Microsoft.AspNetCore.Mvc;

namespace DotnetTask1_MVCCore_CollectionCRUD.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _repository;
        public ProductController(IProductRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            return View();   
        }
        public IActionResult DisplayAllProducts()
        {
            return View(_repository.DisplayAllProducts());
        }

        public IActionResult DisplayProductsById()
        {
            return View();
        }
        [HttpPost]
        public IActionResult DisplayProductsById(int id)
        {
            var product = _repository.DisplayProductsById(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        public IActionResult AddNewProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddNewProduct(Product product)
        {
            //if (ModelState.IsValid)
            //{
                _repository.AddNewProduct(product);
            //}
            return View();         
        }

        public IActionResult UpdateProductPrice()
        {
            return View();
        }

        [HttpPost]
        public IActionResult UpdateProductPrice(int id, decimal price)
        {
            _repository.UpdateProductPrice(id, price);
            return View();
        }
        public IActionResult Delete()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            _repository.DeleteProduct(id);
            return View();
        }
    }
}
