using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using System.Security.Claims;

namespace Tests.Services
{
    public class AuditLogServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILogRepository> _logRepoMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private readonly AuditLogService _service;

        public AuditLogServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _logRepoMock = new Mock<ILogRepository>();
            _mapperMock = new Mock<IMapper>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();

            _unitOfWorkMock.Setup(u => u.Log).Returns(_logRepoMock.Object);

            _service = new AuditLogService(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _httpContextAccessorMock.Object
            );
        }

        private static HttpContext CreateHttpContext(string userId = "1", string ip = "127.0.0.1")
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
            new Claim(ClaimTypes.NameIdentifier, userId)
        }));

            var context = new DefaultHttpContext
            {
                User = user,
                Connection = { RemoteIpAddress = System.Net.IPAddress.Parse(ip) }
            };

            return context;
        }

        [Fact]
        public async Task SaveLog_ShouldSetProperties_AndSaveLog()
        {
            // Arrange
            var dto = new LogDto
            {
                Action = "Test Action",
                Remarks = "Test Remarks"
            };

            var httpContext = CreateHttpContext();
            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);

            var logEntity = new Log { LogId = Guid.NewGuid() };
            _mapperMock.Setup(m => m.Map<Log>(It.IsAny<LogDto>())).Returns(logEntity);

            // Act
            await _service.SaveLog(dto);

            // Assert
            dto.UserId.Should().Be(1);
            dto.IPAddress.Should().Be("127.0.0.1");
            dto.IsError.Should().BeFalse();
            dto.LogId.Should().NotBe(Guid.Empty);

            _logRepoMock.Verify(r => r.Add(It.IsAny<Log>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
        }

        [Fact]
        public async Task SaveLog_ShouldHandleMissingUserAndErrorMessage()
        {
            // Arrange
            var dto = new LogDto
            {
                Action = "Error Action",
                Remarks = "Error",
                ErrorMessage = "Something went wrong"
            };

            // HttpContext with no user
            var httpContext = new DefaultHttpContext();
            httpContext.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("192.168.1.1");
            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);

            var logEntity = new Log { LogId = Guid.NewGuid() };
            _mapperMock.Setup(m => m.Map<Log>(It.IsAny<LogDto>())).Returns(logEntity);

            // Act
            await _service.SaveLog(dto);

            // Assert
            dto.UserId.Should().BeNull();
            dto.IPAddress.Should().Be("192.168.1.1");
            dto.IsError.Should().BeTrue();
            dto.LogId.Should().NotBe(Guid.Empty);

            _logRepoMock.Verify(r => r.Add(It.IsAny<Log>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
        }
    }
}
