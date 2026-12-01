using Ecommerce.Api.Controllers;
using Ecommerce.Api.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Ecommerce.Api.Tests.Controllers
{
    public class CartControllerTests
    {
        private readonly Mock<ICartRepository> _cartRepository;
        private readonly Mock<IProductRepository> _productRepository;
        private readonly CartController _controller;

        public CartControllerTests()
        {
            _cartRepository = new Mock<ICartRepository>();
            _productRepository = new Mock<IProductRepository>();
            _controller = new CartController(NullLogger<CartController>.Instance, _cartRepository.Object, _productRepository.Object);
        }

        [Fact]
        public void GetCart_ThrowException()
        {
            // Arrange
            _cartRepository.Setup(x => x.GetCart(1)).Throws(new Exception());

            // Act
            var result = _controller.GetCart();

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, objectResult.StatusCode);
            Assert.Equal("Internal server error", objectResult.Value);
        }
    }
}