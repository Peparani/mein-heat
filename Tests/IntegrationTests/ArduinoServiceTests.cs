using BlazorWebApp.Data;
using BlazorWebApp.Data.Entities;
using BlazorWebApp.Services;
using BlazorWebApp.Services.Implementations;
using BlazorWebApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;


namespace Tests.IntegrationTests;

public class ArduinoServiceTests : IAsyncLifetime {
    private IArduinoService _arduinoService;
    private ApplicationDbContext _context;
    private ServiceProvider _serviceProvider;

    public async Task InitializeAsync() {
        var services = new ServiceCollection();

        var connectionString = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING");
        Console.WriteLine(connectionString);

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
                npgsqlOptions.MigrationsAssembly("BlazorWebApp")));

        services.AddScoped<IArduinoService, ArduinoService>();

        _serviceProvider = services.BuildServiceProvider();
        _context = _serviceProvider.GetRequiredService<ApplicationDbContext>();
        _arduinoService = _serviceProvider.GetRequiredService<IArduinoService>();

        await _context.Database.MigrateAsync();
        await _context.Users.ExecuteDeleteAsync();
    }

    public Task DisposeAsync() {
        return Task.CompletedTask;
    }

    /**********************************************/

    [Fact]
    public async Task CreateAsync_CreatesArduinoWithoutId() {
        var arduino = await _arduinoService.CreateAsync("Arduino1", "Description 1");
        Assert.NotEqual(arduino, Guid.Empty);
        Assert.IsType<Guid>(arduino);
    }

    [Fact]
    public async Task CreateAsync_CreatesArduinoWithValidId() {
        var guid = Guid.NewGuid();
        var arduino = await _arduinoService.CreateAsync("Arduino2", "Description 2", guid);
        Assert.NotEqual(arduino, Guid.Empty);
        Assert.Equal(guid, arduino);
        Assert.IsType<Guid>(arduino);
    }

    [Fact]
    public async Task CreateAsync_CreatesArduinoWithEmptyId() {
        var guid = Guid.Empty;
        var arduino = await _arduinoService.CreateAsync("Arduino3", "Description 3", guid);
        Assert.NotEqual(arduino, guid);
        Assert.IsType<Guid>(arduino);
    }

    [Fact]
    public async Task CreateAsync_CreatesArduinoWithNullId() {
        Guid? guid = null;
        var arduino = await _arduinoService.CreateAsync("Arduino3", "Description 3", guid);
        Assert.NotEqual(arduino, guid);
        Assert.NotEqual(arduino, Guid.Empty);
        Assert.IsType<Guid>(arduino);
    }

    [Fact]
    public async Task GetByIdAsync_FindsArduino() {
        var arduino = await _arduinoService.CreateAsync("Arduino2", "Description 2");
        var getArduino = await _arduinoService.GetByIdAsync(arduino);

        Assert.NotNull(getArduino);
        Assert.Equal(arduino, getArduino.ArduinoId);
    }

    [Fact]
    public async Task GetByIdAsync_ArduinoDoesNotExist() {
        var getArduino = await _arduinoService.GetByIdAsync(Guid.NewGuid());

        Assert.Null(getArduino);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesArduino() {
        var oldArduino = await _arduinoService.CreateAsync("Arduino3", "Description 3");
        var newArduino = new Arduino {
            ArduinoId = oldArduino,
            Name = "Arduino3.2",
            Description = "Description New 3"
        };

        var updated = await _arduinoService.UpdateAsync(newArduino);
        var updatedArduino = await _arduinoService.GetByIdAsync(newArduino.ArduinoId);
        Assert.True(updated);
        Assert.Equal(newArduino.Name, updatedArduino.Name);
        Assert.Equal(newArduino.Description, updatedArduino.Description);
    }

    [Fact]
    public async Task UpdateAsync_ArduinoDoesNotExist() {
        var newArduino = new Arduino {
            ArduinoId = Guid.NewGuid(),
            Name = "Arduino3.3",
            Description = "Description New 3.3"
        };

        var updated = await _arduinoService.UpdateAsync(newArduino);
        Assert.False(updated);
    }

    [Fact]
    public async Task DeleteAsync_DeletesArduino() {
        var oldArduino = await _arduinoService.CreateAsync("ArduinoDelete", "Description Delete");
        var deleteArduino = await _arduinoService.DeleteAsync(oldArduino);
        var exists = await _arduinoService.GetByIdAsync(oldArduino);


        Assert.True(deleteArduino);
        Assert.Null(exists);
    }

    [Fact]
    public async Task DeleteAsync_ArduinoDoesNotExist() {
        var deleteArduino = await _arduinoService.DeleteAsync(Guid.NewGuid());

        Assert.False(deleteArduino);
    }
}