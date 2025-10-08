
using WebApi_CollectionCrud.Models;
using WebApi_CollectionCrud.Repositories;

namespace Mvc_Collection_Crud.Repositories
{
    public class CollectionRepo : IProductRepo
    {
        public static List<Product> products = new List<Product>
        {
            new Product { Id = 1,Name="Apple",Price=25 },
            new Product{Id=2,Name="Banana",Price=10}
        };
        public IEnumerable<Product> DisplayAllProducts()
        {
            return products;
        }

        public Product DisplayProductById(int id)
        {
            Product product = products.FirstOrDefault(p => p.Id == id);
            return product;
        }
        public void AddNewProduct(Product product)
        {
            product.Id = products.Max(p => p.Id) + 1;
            products.Add(product);
        }
        public void Patch(Product product)
        {
            Product product1 = DisplayProductById(product.Id);
            if (product1 != null)
            {
                if (product.Name != null)
                { product1.Name = product.Name; }
                if (product.Price != null)
                { product1.Price = product.Price; }
            }
        }

        public void DeleteProduct(int id)
        {
            Product product1 = DisplayProductById(id);
            if (product1 != null)
            {
                products.Remove(product1);
            }
        }
        public void Update(Product product)
        {
            Product product1 = DisplayProductById(product.Id);
            if (product1 != null)
            {
                product1.Price = product.Price;
                product1.Name = product.Name;
            }
        }
        public bool IsExists(int id)
        {
            return products.Any(p => p.Id == id);
        }

    }
}
