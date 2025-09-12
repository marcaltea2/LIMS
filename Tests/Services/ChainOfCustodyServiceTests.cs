using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Tests.TestsData;

namespace Tests.Services
{
    public class ChainOfCustodyServiceTests
    {
        private readonly Mock<IUnitOfWork> _uowMock;
        private readonly Mock<IChainOfCustodyRepository> _cocRepoMock;
        private readonly Mock<IAuditLogService> _auditMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;

        private readonly ChainOfCustodyService _service;

        public ChainOfCustodyServiceTests()
        {
            _uowMock = new Mock<IUnitOfWork>();
            _cocRepoMock = new Mock<IChainOfCustodyRepository>();
            _auditMock = new Mock<IAuditLogService>();
            _mapperMock = new Mock<IMapper>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();

            // Setup UnitOfWork repo
            _uowMock.Setup(u => u.ChainOfCustody).Returns(_cocRepoMock.Object);

            // Fake HttpContext with UserId = 1
            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, "1") };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);
            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(new DefaultHttpContext { User = principal });

           // _service = new ChainOfCustodyService(_uowMock.Object, _mapperMock.Object, _auditMock.Object, _httpContextAccessorMock.Object);
        }

        [Fact]
        public async Task Save_ShouldReturnDto_WhenSuccessful()
        {
            // Arrange
            var dto = ChainOfCustodyData.GetCOC();
            var entity = new ChainOfCustody { COCId = 1, Samples = new List<Sample> { new Sample { SampleId = dto.Samples.First().SampleId } } };

            _mapperMock.Setup(m => m.Map<ChainOfCustody>(dto)).Returns(entity);
            _mapperMock.Setup(m => m.Map<ChainOfCustodyDto>(entity)).Returns(dto);

            // Act
            var result = await _service.Save(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(dto.COCId, result.COCId);

            _cocRepoMock.Verify(r => r.Add(It.IsAny<ChainOfCustody>()), Times.Once);
            _uowMock.Verify(u => u.Save(), Times.Once);
            _auditMock.Verify(a => a.SaveLog(It.IsAny<LogDto>()), Times.Once);
        }

        [Fact]
        public async Task Update_ShouldReturnDto_WhenSuccessful()
        {
            // Arrange
            var dto = ChainOfCustodyData.GetCOC();
            var entity = new ChainOfCustody { COCId = 1, Samples = new List<Sample> { new Sample { SampleId = dto.Samples.First().SampleId } } };

            _mapperMock.Setup(m => m.Map<ChainOfCustody>(dto)).Returns(entity);
            _mapperMock.Setup(m => m.Map<ChainOfCustodyDto>(entity)).Returns(dto);

            _cocRepoMock.Setup(r => r.UpdateCOC(entity)).ReturnsAsync(entity);

            // Act
            var result = await _service.Update(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(dto.COCId, result.COCId);

            _cocRepoMock.Verify(r => r.UpdateCOC(It.IsAny<ChainOfCustody>()), Times.Once);
            _uowMock.Verify(u => u.Save(), Times.Once);
            _auditMock.Verify(a => a.SaveLog(It.IsAny<LogDto>()), Times.Once);
        }

        [Fact]
        public async Task Delete_ShouldReturnFalse_WhenNotFound()
        {
            // Arrange
            _cocRepoMock.Setup(r => r.Get(It.IsAny<Expression<Func<ChainOfCustody, bool>>>(), null)).ReturnsAsync((ChainOfCustody)null);

            // Act
            var result = await _service.Delete(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task Delete_ShouldReturnTrue_WhenFound()
        {
            // Arrange
            var entity = new ChainOfCustody { COCId = 1, Samples = new List<Sample>() };
            _cocRepoMock.Setup(r => r.Get(It.IsAny<Expression<Func<ChainOfCustody, bool>>>(), null)).ReturnsAsync(entity);

            // Act
            var result = await _service.Delete(1);

            // Assert
            Assert.True(result);
            _cocRepoMock.Verify(r => r.SoftRemove(entity), Times.Once);
            _uowMock.Verify(u => u.Save(), Times.Once);
            _auditMock.Verify(a => a.SaveLog(It.IsAny<LogDto>()), Times.Once);
        }
    }
}
