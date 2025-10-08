using DotnetTask1_MVCCore_CollectionCRUD.Models;

namespace DotnetTask1_MVCCore_CollectionCRUD.Repository
{
    public interface IProductRepository
    {
        IEnumerable<Product> DisplayAllProducts();

        Product DisplayProductsById(int id);
        void AddNewProduct(Product product);
        void UpdateProductPrice(int id,decimal Price);
        void DeleteProduct(int id);
    }
}
