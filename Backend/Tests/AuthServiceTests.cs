using Backend.Models;
using Backend.Services;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;
using Backend.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Backend.Tests
{
    public class AuthServiceTests
    {
        private readonly IAuthService _authService;
        private readonly AppDbContext _context;
        public AuthServiceTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;
            _context = new AppDbContext(options);
            var inMemorySettings = new Dictionary<string, string> {
                {"Jwt:Key", "testkey1234567890"},
                {"Jwt:Issuer", "TestIssuer"},
                {"Jwt:Audience", "TestAudience"}
            };
            var config = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();
            _authService = new AuthService(_context, config);
        }

        [Fact]
        public async Task Register_And_Login_Works()
        {
            var user = await _authService.RegisterAsync("test@test.com", "Password123!", UserRole.Student, "Test User");
            Assert.NotNull(user);
            var token = await _authService.LoginAsync("test@test.com", "Password123!");
            Assert.NotNull(token);
        }
    }
}
