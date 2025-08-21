using BlazorWebApp.Data;
using BlazorWebApp.Data.Entities;
using BlazorWebApp.Services;
using BlazorWebApp.Services.Implementations;
using BlazorWebApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;


namespace Tests.IntegrationTests;

public class GroupServiceTests : IAsyncLifetime {
    private ApplicationDbContext _context;
    private IGroupService _groupService;
    private ServiceProvider _serviceProvider;

    public async Task InitializeAsync() {
        var services = new ServiceCollection();

        var connectionString = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING");
        Console.WriteLine(connectionString);

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
                npgsqlOptions.MigrationsAssembly("BlazorWebApp")));

        services.AddScoped<IGroupService, GroupService>();

        _serviceProvider = services.BuildServiceProvider();
        _context = _serviceProvider.GetRequiredService<ApplicationDbContext>();
        _groupService = _serviceProvider.GetRequiredService<IGroupService>();

        await _context.Database.MigrateAsync();
        await _context.Users.ExecuteDeleteAsync();
    }

    public Task DisposeAsync() {
        return Task.CompletedTask;
    }

    /**********************************************/

    [Fact]
    public async Task CreateAsync_CreatesGroup() {
        var group = await _groupService.CreateAsync("Group1");
        Assert.NotEqual(group, Guid.Empty);
        Assert.IsType<Guid>(group);
    }

    [Fact]
    public async Task GetByIdAsync_FindsGroup() {
        var group = await _groupService.CreateAsync("Group2");
        var getGroup = await _groupService.GetByIdAsync(group);
        Assert.NotNull(getGroup);
        Assert.Equal(group, getGroup.GroupId);
    }

    [Fact]
    public async Task GetByIdAsync_DoesNotFindGroup() {
        var group = await _groupService.GetByIdAsync(Guid.NewGuid());
        Assert.Null(group);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesGroup() {
        var oldGroup = await _groupService.CreateAsync("Group33");
        var newGroup = new Group {
            GroupId = oldGroup,
            Name = "UpdatedGroup33"
        };

        var updated = await _groupService.UpdateAsync(newGroup);
        Assert.True(updated);
        Assert.Equal("UpdatedGroup33", newGroup.Name);
    }

    [Fact]
    public async Task UpdateAsync_GroupDoesNotExist() {
        var newGroup = new Group {
            GroupId = Guid.NewGuid(),
            Name = "UpdatedGroup404"
        };

        var updated = await _groupService.UpdateAsync(newGroup);
        Assert.False(updated);
    }

    [Fact]
    public async Task DeleteAsync_DeletesGroup() {
        var group = await _groupService.CreateAsync("Group54");
        var deleteGroup = await _groupService.DeleteAsync(group);

        Assert.True(deleteGroup);
    }

    [Fact]
    public async Task DeleteAsync_GroupDoesNotExist() {
        var group = await _groupService.DeleteAsync(Guid.NewGuid());

        Assert.False(group);
    }
}