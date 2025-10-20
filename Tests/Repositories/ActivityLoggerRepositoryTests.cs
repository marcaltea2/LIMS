using Data_Access.Repositories;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tests.Base;

namespace Tests.Repositories
{
    public class ActivityLoggerRepositoryTests : TestBase
    {
        [Fact]
        public async Task LogInfoAsync_ShouldAddInfoLog_ToDatabase()
        {
            // Arrange
            var logger = CreateLoggerMock<ActivityLoggerRepository>();
            var httpContext = new Mock<IHttpContextAccessor>();
            var repo = new ActivityLoggerRepository(_db, logger.Object, httpContext.Object);

            // Act
            await repo.LogInfoAsync("CreateUser", "User created successfully", 1, "127.0.0.1");

            // Assert
            var logs = await _db.Logs.ToListAsync();
            logs.Should().HaveCount(1);

            var log = logs.First();
            log.Action.Should().Be("CreateUser");
            log.Remarks.Should().Be("User created successfully");
            log.IsError.Should().BeFalse();
            log.UserId.Should().Be(1);
            log.IPAddress.Should().Be("127.0.0.1");
        }

        [Fact]
        public async Task LogErrorAsync_ShouldAddErrorLog_ToDatabase()
        {
            // Arrange
            var logger = CreateLoggerMock<ActivityLoggerRepository>();
            var httpContext = new Mock<IHttpContextAccessor>();
            var repo = new ActivityLoggerRepository(_db, logger.Object, httpContext.Object);

            var ex = new InvalidOperationException("Something failed", new Exception("Inner error"));
            var logId = Guid.NewGuid();

            // Act
            await repo.LogErrorAsync(logId, "DeleteUser", ex, 2, "10.0.0.2");

            // Assert
            var logs = await _db.Logs.ToListAsync();
            logs.Should().HaveCount(1);

            var log = logs.First();
            log.IsError.Should().BeTrue();
            log.ErrorMessage.Should().Be("Something failed");
            log.Remarks.Should().Be("Inner error");
        }
    }
}
