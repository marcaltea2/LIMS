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
    public class ClientServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IClientRepository> _clientRepoMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IAuditLogService> _auditLogServiceMock;
        private readonly ClientService _service;

        public ClientServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _clientRepoMock = new Mock<IClientRepository>();
            _mapperMock = new Mock<IMapper>();
            _auditLogServiceMock = new Mock<IAuditLogService>();

            _unitOfWorkMock.Setup(u => u.Client).Returns(_clientRepoMock.Object);

            _service = new ClientService(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _auditLogServiceMock.Object
            );
        }

        [Fact]
        public async Task Save_ShouldAddClient_AndReturnMappedDto()
        {
            // Arrange
            var dto = new ClientDto { ClientName = "Test Client" };
            var client = new Client { ClientId = 1, ClientName = "Test Client" };

            _mapperMock.Setup(m => m.Map<Client>(dto)).Returns(client);
            _mapperMock.Setup(m => m.Map<ClientDto>(client)).Returns(dto);

            // Act
            var result = await _service.Save(dto);

            // Assert
            _clientRepoMock.Verify(r => r.Add(client), Times.Once);
            _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
            _auditLogServiceMock.Verify(a => a.SaveLog(It.IsAny<LogDto>()), Times.Once);

            result.Should().NotBeNull();
            result.ClientName.Should().Be("Test Client");
        }

        [Fact]
        public async Task Update_ShouldUpdateClient_AndReturnMappedDto()
        {
            // Arrange
            var dto = new ClientDto { ClientName = "Updated Client" };
            var client = new Client { ClientId = 1, ClientName = "Updated Client" };

            _mapperMock.Setup(m => m.Map<Client>(dto)).Returns(client);
            _mapperMock.Setup(m => m.Map<ClientDto>(client)).Returns(dto);

            // Act
            var result = await _service.Update(dto);

            // Assert
            _clientRepoMock.Verify(r => r.Update(client), Times.Once);
            _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
            _auditLogServiceMock.Verify(a => a.SaveLog(It.IsAny<LogDto>()), Times.Once);

            result.ClientName.Should().Be("Updated Client");
        }

        [Fact]
        public async Task Delete_ShouldReturnFalse_WhenClientNotFound()
        {
            // Arrange
            _clientRepoMock.Setup(r => r.Get(It.IsAny<Expression<Func<Client, bool>>>(), null))
                .ReturnsAsync((Client)null);

            // Act
            var result = await _service.Delete(1);

            // Assert
            result.Should().BeFalse();
            _clientRepoMock.Verify(r => r.SoftRemove(It.IsAny<Client>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Save(), Times.Never);
        }

        [Fact]
        public async Task Delete_ShouldSoftRemoveClient_AndReturnTrue()
        {
            // Arrange
            var client = new Client { ClientId = 1, ClientName = "Test Client" };
            _clientRepoMock.Setup(r => r.Get(It.IsAny<Expression<Func<Client, bool>>>(), null))
                .ReturnsAsync(client);

            // Act
            var result = await _service.Delete(1);

            // Assert
            result.Should().BeTrue();
            _clientRepoMock.Verify(r => r.SoftRemove(client), Times.Once);
            _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
            _auditLogServiceMock.Verify(a => a.SaveLog(It.IsAny<LogDto>()), Times.Once);
        }

        [Fact]
        public async Task Get_ShouldReturnMappedDto_WhenClientExists()
        {
            // Arrange
            var client = new Client { ClientId = 1, ClientName = "Client A" };
            var dto = new ClientDto { ClientName = "Client A" };

            _clientRepoMock.Setup(r => r.Get(It.IsAny<Expression<Func<Client, bool>>>(), null))
                .ReturnsAsync(client);
            _mapperMock.Setup(m => m.Map<ClientDto>(client)).Returns(dto);

            // Act
            var result = await _service.Get(c => c.ClientId == 1);

            // Assert
            result.Should().NotBeNull();
            result.ClientName.Should().Be("Client A");
        }

        [Fact]
        public async Task Get_ShouldReturnNull_WhenClientNotFound()
        {
            // Arrange
            _clientRepoMock.Setup(r => r.Get(It.IsAny<Expression<Func<Client, bool>>>(), null))
                .ReturnsAsync((Client)null);

            // Act
            var result = await _service.Get(c => c.ClientId == 1);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetAll_ShouldReturnMappedClients_WhenClientsExist()
        {
            // Arrange
            var clients = new List<Client>
        {
            new Client { ClientId = 1, ClientName = "Client A" },
            new Client { ClientId = 2, ClientName = "Client B" }
        };

            var clientDtos = new List<ClientDto>
        {
            new ClientDto { ClientName = "Client A" },
            new ClientDto { ClientName = "Client B" }
        };

            _clientRepoMock.Setup(r => r.GetAll(null, null)).ReturnsAsync(clients);
            _mapperMock.Setup(m => m.Map<IEnumerable<ClientDto>>(clients)).Returns(clientDtos);

            // Act
            var result = await _service.GetAll();

            // Assert
            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetAll_ShouldReturnNull_WhenNoClientsExist()
        {
            // Arrange
            _clientRepoMock.Setup(r => r.GetAll(null, null)).ReturnsAsync((IEnumerable<Client>)null);

            // Act
            var result = await _service.GetAll();

            // Assert
            result.Should().BeNull();
        }
    }
}
