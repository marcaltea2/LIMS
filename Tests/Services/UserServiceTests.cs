using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly Mock<IAuditLogService> _auditLogServiceMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly UserService _service;

        public UserServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _userRepoMock = new Mock<IUserRepository>();
            _auditLogServiceMock = new Mock<IAuditLogService>();
            _mapperMock = new Mock<IMapper>();

            _unitOfWorkMock.Setup(u => u.User).Returns(_userRepoMock.Object);

            _service = new UserService(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _auditLogServiceMock.Object
            );
        }

        private void SetupGetUser(User? user = null)
        {
            _userRepoMock
                .Setup(r => r.Get(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<string>()))
                .ReturnsAsync(user);
        }

        private void SetupSaveUser(bool success = true)
        {
            var result = success ? IdentityResult.Success :
                IdentityResult.Failed(new IdentityError { Description = "Invalid" });

            _userRepoMock
                .Setup(r => r.SaveUser(It.IsAny<User>(), It.IsAny<string>()))
                .ReturnsAsync(result);
        }

        private void SetupMapper(UserDto dto, User entity)
        {
            _mapperMock.Setup(m => m.Map<User>(dto)).Returns(entity);
            _mapperMock.Setup(m => m.Map<UserDto>(entity)).Returns(dto);
        }

        private void VerifyAuditLogCalled(Times times)
        {
            _auditLogServiceMock.Verify(a => a.SaveLog(It.IsAny<LogDto>()), times);
        }

        // ------------------ TESTS ------------------

        [Fact]
        public async Task Save_ShouldFail_WhenUsernameExists()
        {
            var dto = new UserDto { Username = "existingUser" };
            SetupGetUser(new User { UserName = "existingUser", IsActive = true });

            var result = await _service.Save(dto);

            result.Success.Should().BeFalse();
            result.Message.Should().Contain("Username already exists");
        }

        [Fact]
        public async Task Save_ShouldFail_WhenSaveUserFails()
        {
            var dto = new UserDto { Username = "newuser", Password = "pass" };
            SetupGetUser(null); // No existing user
            SetupSaveUser(false); // Fail
            SetupMapper(dto, new User());

            var result = await _service.Save(dto);

            result.Success.Should().BeFalse();
            result.Message.Should().Contain("Failed to create user");
        }

        [Fact]
        public async Task Save_ShouldSucceed_WhenSaveUserSucceeds()
        {
            var dto = new UserDto { Username = "newuser", Password = "pass" };
            var savedUser = new User { Id = 1, UserName = "newuser" };

            _userRepoMock.SetupSequence(r => r.Get(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<string>()))
                         .ReturnsAsync((User)null)  // First call: no existing user
                         .ReturnsAsync(savedUser); // Second call: return saved user

            _userRepoMock.Setup(r => r.SaveUser(It.IsAny<User>(), It.IsAny<string>()))
                         .ReturnsAsync(IdentityResult.Success);

            _mapperMock.Setup(m => m.Map<User>(dto)).Returns(savedUser);
            _mapperMock.Setup(m => m.Map<UserDto>(savedUser)).Returns(new UserDto { Username = "newuser" });

            var result = await _service.Save(dto);

            result.Success.Should().BeTrue();
            result.Message.Should().Be("User has been saved successfully.");
            result.User.Should().NotBeNull();
            result.User!.Username.Should().Be("newuser");
            _auditLogServiceMock.Verify(a => a.SaveLog(It.IsAny<LogDto>()), Times.Once());
        }

        [Fact]
        public async Task Delete_ShouldFail_WhenUserNotFound()
        {
            SetupGetUser(null);

            var result = await _service.Delete(1);

            result.Success.Should().BeFalse();
            result.Message.Should().Contain("not found");
        }

        [Fact]
        public async Task Delete_ShouldSucceed_WhenUserFound()
        {
            var user = new User { Id = 1, UserName = "deleteMe" };
            SetupGetUser(user);

            var result = await _service.Delete(1);

            result.Success.Should().BeTrue();
            VerifyAuditLogCalled(Times.Once());
            _userRepoMock.Verify(r => r.SoftRemove(user), Times.Once);
        }

        [Fact]
        public async Task GetUsers_ShouldReturnUsers_WhenTheyExist()
        {
            var users = new List<User> { new User { Id = 1, UserName = "test" } };
            _userRepoMock.Setup(r => r.GetUsers()).ReturnsAsync(users);
            _mapperMock.Setup(m => m.Map<IEnumerable<UserDto>>(users))
                       .Returns(new List<UserDto> { new UserDto { Username = "test" } });

            var result = await _service.GetUsers();

            result.Should().NotBeNull().And.HaveCount(1);
        }

        [Fact]
        public async Task GetUser_ShouldReturnNull_WhenNotFound()
        {
            _userRepoMock.Setup(r => r.GetUser(1)).ReturnsAsync((User?)null);

            var result = await _service.GetUser(1);

            result.Should().BeNull();
        }
    }
}
