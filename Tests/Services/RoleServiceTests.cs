using Applications.DTOs;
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
    public class RoleServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IRoleRepository> _roleRepoMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly RoleService _service;

        public RoleServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _roleRepoMock = new Mock<IRoleRepository>();
            _mapperMock = new Mock<IMapper>();

            _unitOfWorkMock.Setup(u => u.Role).Returns(_roleRepoMock.Object);

            _service = new RoleService(_unitOfWorkMock.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnMappedRoles_WhenRolesExist()
        {
            // Arrange
            var roles = new List<Role>
            {
                new Role { Id = 1, RoleName = "Admin" },
                new Role { Id = 2, RoleName = "User" }
            };

            var mappedRoles = new List<RoleDto>
            {
                new RoleDto { id = 1, RoleName = "Admin" },
                new RoleDto { id = 2, RoleName = "User" }
            };

            _roleRepoMock
                .Setup(r => r.GetAll(It.IsAny<Expression<Func<Role, bool>>>(), It.IsAny<string>()))
                .ReturnsAsync(roles);

            _mapperMock
                .Setup(m => m.Map<IEnumerable<RoleDto>>(roles))
                .Returns(mappedRoles);

            // Act
            var result = await _service.GetAll();

            // Assert
            result.Should().NotBeNull()
                  .And.HaveCount(2)
                  .And.ContainSingle(r => r.RoleName == "Admin");

            _roleRepoMock.Verify(r => r.GetAll(It.IsAny<Expression<Func<Role, bool>>>(), It.IsAny<string>()), Times.Once);
            _mapperMock.Verify(m => m.Map<IEnumerable<RoleDto>>(roles), Times.Once);
        }

        [Fact]
        public async Task GetAll_ShouldReturnNull_WhenRepositoryReturnsNull()
        {
            // Arrange
            _roleRepoMock
                .Setup(r => r.GetAll(It.IsAny<Expression<Func<Role, bool>>>(), It.IsAny<string>()))
                .ReturnsAsync((IEnumerable<Role>?)null);

            // Act
            var result = await _service.GetAll();

            // Assert
            result.Should().BeNull();
            _mapperMock.Verify(m => m.Map<IEnumerable<RoleDto>>(It.IsAny<IEnumerable<Role>>()), Times.Never);
        }
    }
}
