using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using Domain.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IAuthRepository> _authRepositoryMock;
        private readonly Mock<IAuditLogService> _auditLogServiceMock;
        private readonly AuthService _service;

        public AuthServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _authRepositoryMock = new Mock<IAuthRepository>();
            _auditLogServiceMock = new Mock<IAuditLogService>();

            _unitOfWorkMock.Setup(u => u.Auth).Returns(_authRepositoryMock.Object);

            _service = new AuthService(_unitOfWorkMock.Object, _auditLogServiceMock.Object);
        }

        [Fact]
        public async Task Login_ShouldLogSuccess_WhenLoginSucceeds()
        {
            // Arrange
            var username = "testuser";
            var password = "password";
            var signInResult = SignInResult.Success;

            _authRepositoryMock
                .Setup(r => r.Login(username, password))
                .ReturnsAsync(signInResult);

            // Act
            var result = await _service.Login(username, password);

            // Assert
            result.Should().Be(signInResult);

            _auditLogServiceMock.Verify(a =>
                a.SaveLog(It.Is<LogDto>(l =>
                    l.Action == "Login" &&
                    l.Remarks.Contains("successfully logged in"))),
                Times.Once);
        }

        [Fact]
        public async Task Login_ShouldLogFailure_WhenLoginFails()
        {
            // Arrange
            var username = "baduser";
            var password = "wrongpass";
            var signInResult = SignInResult.Failed;

            _authRepositoryMock
                .Setup(r => r.Login(username, password))
                .ReturnsAsync(signInResult);

            // Act
            var result = await _service.Login(username, password);

            // Assert
            result.Should().Be(signInResult);

            _auditLogServiceMock.Verify(a =>
                a.SaveLog(It.Is<LogDto>(l =>
                    l.Action == "Login" &&
                    l.Remarks.Contains("Failed login attempt"))),
                Times.Once);
        }

        [Fact]
        public async Task SignInAzureUser_ShouldLogSuccess_WhenResultIsTrue()
        {
            // Arrange
            var principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim("preferred_username", "azureuser@example.com")
            }));

            _authRepositoryMock
                .Setup(r => r.SignInAzureUser(principal, It.IsAny<HttpContext>()))
                .ReturnsAsync(true);

            // Act
            var result = await _service.SignInAzureUser(principal, new DefaultHttpContext());

            // Assert
            result.Should().BeTrue();
            _auditLogServiceMock.Verify(a =>
                a.SaveLog(It.Is<LogDto>(l =>
                    l.Action == "Azure Login" &&
                    l.Remarks.Contains("successfully logged in"))),
                Times.Once);
        }

        [Fact]
        public async Task SignInAzureUser_ShouldLogFailure_WhenResultIsFalse()
        {
            // Arrange
            var principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Email, "azureuser@example.com")
            }));

            _authRepositoryMock
                .Setup(r => r.SignInAzureUser(principal, It.IsAny<HttpContext>()))
                .ReturnsAsync(false);

            // Act
            var result = await _service.SignInAzureUser(principal, new DefaultHttpContext());

            // Assert
            result.Should().BeFalse();
            _auditLogServiceMock.Verify(a =>
                a.SaveLog(It.Is<LogDto>(l =>
                    l.Action == "Azure Login" &&
                    l.Remarks.Contains("failed to log in"))),
                Times.Once);
        }

        [Fact]
        public async Task Logout_ShouldLogAndCallRepositoryLogout()
        {
            // Arrange
            var context = new DefaultHttpContext();

            // Act
            await _service.Logout(context);

            // Assert
            _auditLogServiceMock.Verify(a =>
                a.SaveLog(It.Is<LogDto>(l =>
                    l.Action == "Logout" &&
                    l.Remarks == "User logout")),
                Times.Once);

            _authRepositoryMock.Verify(r => r.Logout(context), Times.Once);
        }
    }
}
