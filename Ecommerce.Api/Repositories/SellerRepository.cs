using Dapper;
using Ecommerce.Api.Models;
using Ecommerce.Api.Queries;
using Ecommerce.Api.Repositories.Interfaces;

namespace Ecommerce.Api.Repositories
{
    public class SellerRepository : RepositoryBase, ISellerRepository
    {
        public SellerRepository(IConfiguration configuration) : base(configuration)
        {
        }

        public bool Create(Seller seller)
        {
            using (var connection = CreateConnection())
            {
                if(connection.Execute(SellerQueries.qCreate, seller) > 0)
                {
                    return true;
                }
                return false;
            }
        }

        public Product? CreateProduct(Product product, int userId)
        {
            using (var connection = CreateConnection())
            {
                return connection.QueryFirstOrDefault<Product>(SellerQueries.qCreateProduct, new
                {
                    CategoryId = product.CategoryId,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    Image = product.Image,
                    UserId = userId
                });
            }
        }

        public int DeleteProduct(int productId, int userId)
        {
            using (var connection = CreateConnection())
            {
                return connection.Execute(SellerQueries.qDeleteProduct, new {ProductId = productId, UserId = userId});
            }
        }

        public Product? GetProduct(int userId, int productId)
        {
            using (var connection = CreateConnection())
            {
                return connection.QueryFirstOrDefault<Product>(SellerQueries.qGetProduct, new { UserId = userId, ProductId = productId });
            }
        }

        public List<Product> GetProducts(int userId)
        {
            using (var connection = CreateConnection())
            {
                return connection.Query<Product>(SellerQueries.qGetProducts, new {UserId = userId}).ToList();
            }
        }

        public List<Product> GetProductsBySellerId(int sellerId)
        {
            using (var connection = CreateConnection())
            {
                return connection.Query<Product, Seller, Product>(
                    SellerQueries.qGetProductsBySellerId,
                    (product, seller) =>
                    {
                        product.Seller = seller;
                        return product;
                    },
                    new { SellerId = sellerId },
                    splitOn: "id"
                ).ToList();
            }
        }

        public Seller GetProfile(int userId)
        {
            using (var connection = CreateConnection())
            {
                return connection.QueryFirstOrDefault<Seller>(SellerQueries.qGetProfile, new { UserId = userId });
            }
        }

        public Product? UpdateProduct(Product product)
        {
            using (var connection = CreateConnection())
            {
                return connection.QueryFirstOrDefault<Product>(SellerQueries.qUpdateProduct, product);
            }
        }

        public Seller UpdateProfile(Seller seller, int userId)
        {
            using (var connection = CreateConnection())
            {
                return connection.QueryFirstOrDefault<Seller>(SellerQueries.qUpdateProfile, new
                {
                    Name = seller.Name,
                    Description = seller.Description,
                    Image = seller.Image,
                    UserId = userId
                });
            }
        }
    }
}