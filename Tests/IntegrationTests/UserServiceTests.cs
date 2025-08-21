using BlazorWebApp.Data;
using BlazorWebApp.Data.Entities;
using BlazorWebApp.Data.Models;
using BlazorWebApp.Services;
using BlazorWebApp.Services.Implementations;
using BlazorWebApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;


namespace Tests.IntegrationTests;

public class UserServiceTests(ITestOutputHelper testOutputHelper) : IAsyncLifetime {
    private ApplicationDbContext _context;
    private IServiceScope _scope;
    private ServiceProvider _serviceProvider;
    private UserManager<ApplicationUser> _userManager;
    private IUserService _userService;

    public async Task InitializeAsync() {
        var services = new ServiceCollection();
        services.AddLogging();

        var connectionString = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING");
        Console.WriteLine(connectionString);

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
                npgsqlOptions.MigrationsAssembly("BlazorWebApp")));

        services.AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();


        services.AddScoped<IUserService, UserService>();
        _serviceProvider = services.BuildServiceProvider();

        _scope = _serviceProvider.CreateScope();
        var scopedProvider = _scope.ServiceProvider;

        _context = scopedProvider.GetRequiredService<ApplicationDbContext>();
        _userService = scopedProvider.GetRequiredService<IUserService>();
        _userManager = scopedProvider.GetRequiredService<UserManager<ApplicationUser>>();

        _serviceProvider = services.BuildServiceProvider();

        await _context.Database.MigrateAsync();
        var users = _context.Users.ToList();
        foreach (var user in users) await _userManager.DeleteAsync(user);
    }

    public Task DisposeAsync() {
        _scope?.Dispose();
        _serviceProvider?.Dispose();
        return Task.CompletedTask;
    }

    /**********************************************/

    [Fact]
    public async Task CreateAsync_CreatesUserInDatabase() {
        // Arrange
        var username = "testuser1";
        var email = "user1@test.com";
        var password = "P@ssw0rd1!";

        // Act
        var user = await _userService.CreateAsync(username, email, password);
        testOutputHelper.WriteLine($"UserId: {user}");
        Assert.False(string.IsNullOrEmpty(user));

        // Assert
        var dbUser = await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);
        Assert.NotNull(dbUser);
        Assert.Equal(username, dbUser.UserName);
        Assert.Equal(email, dbUser.Email);
        Assert.Equal(user, dbUser.Id);
    }

    [Fact]
    public async Task CreateAsync_FailsOnDuplicateName() {
        // Arrange
        var username = "user";

        var firstResult = await _userService.CreateAsync(username, "user2@test.com", "P@ssw0rd1!");
        Assert.NotEqual(string.Empty, firstResult);

        // Act
        var secondResult = await _userService.CreateAsync(username, "user3@test.com", "P@ssw0rd1!");

        // Assert
        Assert.Equal(string.Empty, secondResult);
    }

    [Fact]
    public async Task CreateAsync_FailsOnDuplicateEmail() {
        // Arrange
        var email = "user@test.com";

        var firstResult = await _userService.CreateAsync("testuser3", email, "P@ssw0rd1!");
        Assert.NotEqual(string.Empty, firstResult);

        var secondResult = await _userService.CreateAsync("testuser5", email, "P@ssw0rd1!");

        // Assert
        Assert.Equal(string.Empty, secondResult);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsUser() {
        var user = await _userService.CreateAsync("testuser4", "testemail@test.com", "P@ssw0rd1!");
        var getUser = await _userService.GetByIdAsync(user);
        Assert.NotNull(getUser);
        Assert.Equal(user, getUser.Id);
    }

    [Fact]
    public async Task GetByIdAsync_UserDoesNotExist() {
        var getUser = await _userService.GetByIdAsync(Guid.NewGuid().ToString());
        Assert.Null(getUser);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesUser() {
        var username = "testuser7";
        var email = "testemail2@user.com";
        var password = "P@ssw0rd1!";
        var user = await _userService.CreateAsync(username, email, password);

        var newUsername = "testuser8";
        var newEmail = "test9@email.com";
        var newPassword = "P@ssw0rd22!";

        var updatedUserData = new ApplicationUser {
            Id = user,
            UserName = newUsername,
            Email = newEmail
        };

        var updatedUser = await _userService.UpdateAsync(updatedUserData, newPassword);
        Assert.True(updatedUser);
    }

    [Fact]
    public async Task UpdateAsync_UpdateFailedOnDuplicateName() {
        var username = "testuser12";
        var email = "testemail12@user.com";
        var password = "P@ssw0rd1!";
        var user = await _userService.CreateAsync(username, email, password);

        var updatedUserData = new ApplicationUser {
            UserName = username,
            Email = "test123@email.com"
        };
        var updatedUser = await _userService.UpdateAsync(updatedUserData);
        Assert.False(updatedUser);
    }

    [Fact]
    public async Task UpdateAsync_UpdateFailedOnDuplicateEmail() {
        var username = "testuser13";
        var email = "testemail13@user.com";
        var password = "P@ssw0rd1!";
        var user = await _userService.CreateAsync(username, email, password);

        var updatedUserData = new ApplicationUser {
            UserName = "Testuser13-2",
            Email = email
        };
        var updatedUser = await _userService.UpdateAsync(updatedUserData);
        Assert.False(updatedUser);
    }

    [Fact]
    public async Task DeleteAsync_DeletesUser() {
        var username = "testuser15";
        var email = "testemail15@user.com";
        var password = "P@ssw0rd1!";
        var user = await _userService.CreateAsync(username, email, password);

        var userDeleted = await _userService.DeleteAsync(user);
        Assert.True(userDeleted);
    }

    [Fact]
    public async Task DeleteAsync_UserDoesNotExist() {
        var userDeleted = await _userService.DeleteAsync(Guid.NewGuid().ToString());
        Assert.False(userDeleted);
    }
}