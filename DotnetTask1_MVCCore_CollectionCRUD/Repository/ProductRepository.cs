
using DotnetTask1_MVCCore_CollectionCRUD.Models;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Collections.Generic;

namespace DotnetTask1_MVCCore_CollectionCRUD.Repository
{
    public class ProductRepository: IProductRepository
    {
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1,Name="jam",Price=20 },
            new Product { Id = 2,Name="coke",Price = 40 },
        };
        public IEnumerable<Product> DisplayAllProducts()
        {
            return _products;
        }
        public Product DisplayProductsById(int id)
        {
            return _products.FirstOrDefault(x => x.Id == id);
        }
        public void AddNewProduct(Product product)
        {
            product.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            _products.Add(product);
        }
        public void UpdateProductPrice(int id, decimal Price)
        {
            var existing=DisplayProductsById(id);
            if (existing != null)
            {
                existing.Price = (double)Price;
            }
             
        }
        public void DeleteProduct(int id)
        {
            var existing = DisplayProductsById(id);
            if (existing != null)
            {
                _products.Remove(existing);
            }
        }

        
    }
}
