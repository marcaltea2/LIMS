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

namespace Tests.Services
{
    public class ChainOfCustodyServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IChainOfCustodyRepository> _chainOfCustodyRepoMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IAuditLogService> _auditLogServiceMock;
        private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private readonly ChainOfCustodyService _service;

        public ChainOfCustodyServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _chainOfCustodyRepoMock = new Mock<IChainOfCustodyRepository>();
            _mapperMock = new Mock<IMapper>();
            _auditLogServiceMock = new Mock<IAuditLogService>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();

            _unitOfWorkMock.Setup(u => u.ChainOfCustody).Returns(_chainOfCustodyRepoMock.Object);

            _service = new ChainOfCustodyService(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _auditLogServiceMock.Object,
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
                Connection = { RemoteIpAddress = IPAddress.Parse(ip) }
            };

            return context;
        }

        [Fact]
        public async Task Save_ShouldAddChainOfCustody_AndReturnDto()
        {
            // Arrange
            var dto = new ChainOfCustodyDto
            {
                Samples = new List<SampleDto> { new SampleDto { SampleId = Guid.NewGuid() } }
            };
            var entity = new ChainOfCustody { Samples = new List<Sample> { new Sample() } };

            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(CreateHttpContext());

            _mapperMock.Setup(m => m.Map<ChainOfCustody>(dto)).Returns(entity);
            _mapperMock.Setup(m => m.Map<ChainOfCustodyDto>(entity)).Returns(dto);

            // Act
            var result = await _service.Save(dto);

            // Assert
            result.Should().NotBeNull();
            _chainOfCustodyRepoMock.Verify(r => r.Add(It.IsAny<ChainOfCustody>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
            _auditLogServiceMock.Verify(a => a.SaveLog(It.IsAny<LogDto>()), Times.Once);
        }

        [Fact]
        public async Task Update_ShouldModifyChainOfCustody_AndReturnDto()
        {
            // Arrange
            var dto = new ChainOfCustodyDto
            {
                COCId = 1,
                Client = new ClientDto { ClientId = 1, ClientName = "Test Client" },
                Samples = new List<SampleDto>
                {
                    new SampleDto { SampleId = Guid.Empty, QRCode = "" }, // Empty GUID to test generation
                    new SampleDto { SampleId = Guid.NewGuid(), QRCode = "existing-qr" }
                }
            };

            var entity = new ChainOfCustody
            {
                COCId = dto.COCId,
                Samples = new List<Sample>
        {
            new Sample { SampleId = Guid.Empty, QRCode = "" },
            new Sample { SampleId = dto.Samples[1].SampleId, QRCode = "existing-qr" }
        }
            };

            var updatedEntity = new ChainOfCustody
            {
                COCId = dto.COCId,
                ModifiedBy = 123,
                ModifiedDate = DateTime.UtcNow
            };

            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(CreateHttpContext());
            _mapperMock.Setup(m => m.Map<ChainOfCustody>(dto)).Returns(entity);
            _mapperMock.Setup(m => m.Map<ChainOfCustodyDto>(updatedEntity)).Returns(dto);
            _chainOfCustodyRepoMock.Setup(r => r.UpdateCOC(It.IsAny<ChainOfCustody>())).ReturnsAsync(updatedEntity);
            _unitOfWorkMock.Setup(u => u.Save()).Returns(Task.CompletedTask);
            _auditLogServiceMock.Setup(a => a.SaveLog(It.IsAny<LogDto>())).Returns(Task.CompletedTask);

            // Act
            var result = await _service.Update(dto);

            // Assert
            result.Should().NotBeNull();

            // Verify Client was set to null on the DTO
            dto.Client.Should().BeNull();

            // Verify the entity modifications
            _chainOfCustodyRepoMock.Verify(r => r.UpdateCOC(It.Is<ChainOfCustody>(c =>
                c.ModifiedBy == 123 &&
                //c.ModifiedDate.Date == DateTime.UtcNow.Date &&
                c.Client == null &&
                c.Samples.Any(s => s.SampleId != Guid.Empty) && // Verify new GUID was generated
                c.Samples.Any(s => !string.IsNullOrEmpty(s.QRCode)) // Verify QR codes exist
            )), Times.Once);

            _unitOfWorkMock.Verify(u => u.Save(), Times.Once);

            _auditLogServiceMock.Verify(a => a.SaveLog(It.Is<LogDto>(log =>
                log.Action == "Chain Of Custody Update" &&
                log.Remarks == "Chain Of Custody has been updated."
            )), Times.Once);
        }
            [Fact]
        public async Task Delete_ShouldReturnTrue_WhenEntityExists()
        {
            // Arrange
            var entity = new ChainOfCustody();
            _chainOfCustodyRepoMock.Setup(r => r.Get(It.IsAny<Expression<Func<ChainOfCustody, bool>>>(), null))
                .ReturnsAsync(entity);

            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(CreateHttpContext());

            // Act
            var result = await _service.Delete(1);

            // Assert
            result.Should().BeTrue();
            _chainOfCustodyRepoMock.Verify(r => r.SoftRemove(entity), Times.Once);
            _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
            _auditLogServiceMock.Verify(a => a.SaveLog(It.IsAny<LogDto>()), Times.Once);
        }

        [Fact]
        public async Task Delete_ShouldReturnFalse_WhenEntityDoesNotExist()
        {
            // Arrange
            _chainOfCustodyRepoMock.Setup(r => r.Get(It.IsAny<Expression<Func<ChainOfCustody, bool>>>(), null))
                .ReturnsAsync((ChainOfCustody?)null);

            // Act
            var result = await _service.Delete(1);

            // Assert
            result.Should().BeFalse();
            _chainOfCustodyRepoMock.Verify(r => r.SoftRemove(It.IsAny<ChainOfCustody>()), Times.Never);
        }

        [Fact]
        public async Task Get_ShouldReturnMappedDto_WhenEntityExists()
        {
            // Arrange
            var entity = new ChainOfCustody();
            var dto = new ChainOfCustodyDto();

            _chainOfCustodyRepoMock.Setup(r => r.GetChainOfCustody(It.IsAny<Expression<Func<ChainOfCustody, bool>>>()))
                .ReturnsAsync(entity);
            _mapperMock.Setup(m => m.Map<ChainOfCustodyDto>(entity)).Returns(dto);

            // Act
            var result = await _service.Get(c => c.COCId == 1);

            // Assert
            result.Should().NotBeNull();
            result.Should().Be(dto);
        }

        [Fact]
        public async Task Get_ShouldReturnNull_WhenEntityNotFound()
        {
            // Arrange
            _chainOfCustodyRepoMock.Setup(r => r.GetChainOfCustody(It.IsAny<Expression<Func<ChainOfCustody, bool>>>()))
                .ReturnsAsync((ChainOfCustody?)null);

            // Act
            var result = await _service.Get(c => c.COCId == 1);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetAll_ShouldReturnMappedDtos_WhenEntitiesExist()
        {
            // Arrange
            var entities = new List<ChainOfCustody> { new ChainOfCustody() };
            var dtos = new List<ChainOfCustodyDto> { new ChainOfCustodyDto() };

            _chainOfCustodyRepoMock.Setup(r => r.GetChainOfCustodies(It.IsAny<Expression<Func<ChainOfCustody, bool>>>()))
                .ReturnsAsync(entities);
            _mapperMock.Setup(m => m.Map<IEnumerable<ChainOfCustodyDto>>(entities)).Returns(dtos);

            // Act
            var result = await _service.GetAll();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
        }

        [Fact]
        public async Task GetAll_ShouldReturnNull_WhenNoEntitiesFound()
        {
            // Arrange
            _chainOfCustodyRepoMock.Setup(r => r.GetChainOfCustodies(It.IsAny<Expression<Func<ChainOfCustody, bool>>>()))
                .ReturnsAsync(new List<ChainOfCustody>());

            // Act
            var result = await _service.GetAll();

            // Assert
            result.Should().BeNull();
        }
    }
}
