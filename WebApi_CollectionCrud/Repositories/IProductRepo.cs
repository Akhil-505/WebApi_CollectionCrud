using WebApi_CollectionCrud.Models;

namespace WebApi_CollectionCrud.Repositories
{
    public interface IProductRepo
    {
        IEnumerable<Product> DisplayAllProducts();
        Product DisplayProductById(int id);
        void AddNewProduct(Product product);
        void Patch(Product product);
        void Update(Product product);
        void DeleteProduct(int id);
        bool IsExists(int id);
    }
}
