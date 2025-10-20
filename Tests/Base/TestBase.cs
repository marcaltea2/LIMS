using Data_Access.DbContext;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Base
{
    public abstract class TestBase : IDisposable
    {
        protected readonly DbContextOptions<ApplicationDbContext> _dbOptions;
        protected readonly ApplicationDbContext _db;

        // Identity
        protected readonly Mock<IUserStore<User>> _userStoreMock;
        protected readonly Mock<UserManager<User>> _userManagerMock;
        protected readonly Mock<SignInManager<User>> _signInManagerMock;
        protected readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;
        protected readonly DefaultHttpContext _httpContext;

        protected TestBase()
        {
            _dbOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _db = new ApplicationDbContext(_dbOptions);
            _db.Database.EnsureCreated();

            // HttpContext for Identity
            _httpContext = new DefaultHttpContext();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _httpContextAccessorMock.Setup(a => a.HttpContext).Returns(_httpContext);

            // UserManager mock
            _userStoreMock = new Mock<IUserStore<User>>();
            _userManagerMock = new Mock<UserManager<User>>(
                _userStoreMock.Object,
                null, null, null, null, null, null, null, null
            );

            // SignInManager mock
            _signInManagerMock = new Mock<SignInManager<User>>(
                _userManagerMock.Object,
                _httpContextAccessorMock.Object,
                new Mock<IUserClaimsPrincipalFactory<User>>().Object,
                null, null, null, null
            );
        }

        protected Mock<ILogger<T>> CreateLoggerMock<T>() where T : class
        {
            return new Mock<ILogger<T>>();
        }

        public void Dispose()
        {
            _db.Database.EnsureDeleted();
            _db.Dispose();
        }
    }
}
