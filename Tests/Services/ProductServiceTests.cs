using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IProductRepository> _productRepoMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IAuditLogService> _auditLogServiceMock;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _productRepoMock = new Mock<IProductRepository>();
            _mapperMock = new Mock<IMapper>();
            _auditLogServiceMock = new Mock<IAuditLogService>();

            _unitOfWorkMock.Setup(u => u.Product).Returns(_productRepoMock.Object);

            _service = new ProductService(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _auditLogServiceMock.Object
            );
        }

        [Fact]
        public async Task Save_ShouldAddProduct_AndReturnMappedDto()
        {
            // Arrange
            var dto = new ProductDto { ProductId = 1, ProductName = "Test Product" };
            var product = new Product { ProductId = 1, ProductName = "Test Product" };

            _mapperMock.Setup(m => m.Map<Product>(dto)).Returns(product);
            _productRepoMock.Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>(), "ProductType"))
                .ReturnsAsync(product);
            _mapperMock.Setup(m => m.Map<ProductDto>(product)).Returns(dto);

            // Act
            var result = await _service.Save(dto);

            // Assert
            _productRepoMock.Verify(r => r.Add(product), Times.Once);
            _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
            _auditLogServiceMock.Verify(a => a.SaveLog(It.IsAny<LogDto>()), Times.Once);
            result.Should().NotBeNull();
            result.ProductName.Should().Be("Test Product");
        }

        [Fact]
        public async Task Update_ShouldUpdateProduct_AndReturnMappedDto()
        {
            // Arrange
            var dto = new ProductDto { ProductId = 1, ProductName = "Updated Product" };
            var product = new Product { ProductId = 1, ProductName = "Updated Product" };

            _mapperMock.Setup(m => m.Map<Product>(dto)).Returns(product);
            _productRepoMock.Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>(), "ProductType"))
                .ReturnsAsync(product);
            _mapperMock.Setup(m => m.Map<ProductDto>(product)).Returns(dto);

            // Act
            var result = await _service.Update(dto);

            // Assert
            _productRepoMock.Verify(r => r.Update(product), Times.Once);
            _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
            _auditLogServiceMock.Verify(a => a.SaveLog(It.IsAny<LogDto>()), Times.Once);
            result.ProductName.Should().Be("Updated Product");
        }

        [Fact]
        public async Task Delete_ShouldReturnFalse_WhenProductNotFound()
        {
            // Arrange
            _productRepoMock.Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>(), null))
                .ReturnsAsync((Product)null);

            // Act
            var result = await _service.Delete(1);

            // Assert
            result.Should().BeFalse();
            _productRepoMock.Verify(r => r.SoftRemove(It.IsAny<Product>()), Times.Never);
        }

        [Fact]
        public async Task Delete_ShouldSoftRemoveProduct_WhenFound()
        {
            // Arrange
            var product = new Product { ProductId = 1, ProductName = "Test Product" };
            _productRepoMock.Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>(), null))
                .ReturnsAsync(product);

            // Act
            var result = await _service.Delete(1);

            // Assert
            result.Should().BeTrue();
            _productRepoMock.Verify(r => r.SoftRemove(product), Times.Once);
            _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
            _auditLogServiceMock.Verify(a => a.SaveLog(It.IsAny<LogDto>()), Times.Once);
        }

        [Fact]
        public async Task Get_ShouldReturnMappedDto_WhenProductExists()
        {
            // Arrange
            var product = new Product { ProductId = 1, ProductName = "Test Product" };
            var dto = new ProductDto { ProductId = 1, ProductName = "Test Product" };

            _productRepoMock.Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>(), null))
                .ReturnsAsync(product);
            _mapperMock.Setup(m => m.Map<ProductDto>(product)).Returns(dto);

            // Act
            var result = await _service.Get(p => p.ProductId == 1);

            // Assert
            result.Should().NotBeNull();
            result.ProductName.Should().Be("Test Product");
        }

        [Fact]
        public async Task Get_ShouldReturnNull_WhenProductNotFound()
        {
            // Arrange
            _productRepoMock.Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>(), null))
                .ReturnsAsync((Product)null);

            // Act
            var result = await _service.Get(p => p.ProductId == 1);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetAll_ShouldReturnListOfProducts_WhenProductsExist()
        {
            // Arrange
            var products = new List<Product> { new Product { ProductId = 1, ProductName = "P1" } };
            var dtos = new List<ProductDto> { new ProductDto { ProductId = 1, ProductName = "P1" } };

            _productRepoMock.Setup(r => r.GetAll(null, null)).ReturnsAsync(products);
            _mapperMock.Setup(m => m.Map<IEnumerable<ProductDto>>(products)).Returns(dtos);

            // Act
            var result = await _service.GetAll();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
        }

        [Fact]
        public async Task GetAll_ShouldReturnNull_WhenNoProductsExist()
        {
            // Arrange
            _productRepoMock.Setup(r => r.GetAll(null, null)).ReturnsAsync((IEnumerable<Product>)null);

            // Act
            var result = await _service.GetAll();

            // Assert
            result.Should().BeNull();
        }
    }
}
