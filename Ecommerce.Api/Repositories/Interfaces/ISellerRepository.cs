using Ecommerce.Api.Models;

namespace Ecommerce.Api.Repositories.Interfaces
{
    public interface ISellerRepository
    {
        bool Create(Seller seller);
        List<Product> GetProducts(int userId);
        int DeleteProduct(int productId, int userId);
        Product? GetProduct(int userId, int productId);
        Product? UpdateProduct(Product product);
        Product? CreateProduct(Product product, int userId);
        List<Product> GetProductsBySellerId(int sellerId);
        Seller GetProfile(int userId);
        Seller UpdateProfile(Seller seller, int userId);
    }
}