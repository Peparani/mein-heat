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

public class RelationshipServiceTests(ITestOutputHelper testOutputHelper) : IAsyncLifetime {
    private IArduinoService _arduinoService;
    private ApplicationDbContext _context;
    private IGroupService _groupService;
    private IRelationshipService _relationshipService;
    private IServiceScope _scope;
    private ServiceProvider _serviceProvider;
    private UserManager<ApplicationUser> _userManager;
    private IUserService _userService;

    public async Task InitializeAsync() {
        var services = new ServiceCollection();
        services.AddLogging();

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase("TestDb"));

        services.AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IGroupService, GroupService>();
        services.AddScoped<IArduinoService, ArduinoService>();
        services.AddScoped<IRelationshipService, RelationshipService>();

        var provider = services.BuildServiceProvider();

        _context = provider.GetRequiredService<ApplicationDbContext>();
        _userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();
        _userService = provider.GetRequiredService<IUserService>();
        _groupService = provider.GetRequiredService<IGroupService>();
        _arduinoService = provider.GetRequiredService<IArduinoService>();
        _relationshipService = provider.GetRequiredService<IRelationshipService>();

        _context.Users.RemoveRange(_context.Users);
        _context.Groups.RemoveRange(_context.Groups);
        _context.Arduinos.RemoveRange(_context.Arduinos);
        _context.AdminGroups.RemoveRange(_context.AdminGroups);
        _context.GroupUsers.RemoveRange(_context.GroupUsers);
        _context.ArduinoGroups.RemoveRange(_context.ArduinoGroups);
        await _context.SaveChangesAsync();
    }

    public Task DisposeAsync() {
        _context?.Dispose();
        return Task.CompletedTask;
    }


    /*********************************/
    /**********  AdminGroup  *********/
    /*********************************/


    [Fact]
    public async Task AddAdminToGroupAsync_AddsAdminToGroup() {
        var groupId = await _groupService.CreateAsync("group1");
        Assert.NotEqual(groupId, Guid.Empty);
        var userId = await _userService.CreateAsync("user1", "email@test.com", "P@ssw0rd1!");
        Assert.NotNull(userId);

        var result = await _relationshipService.AddAdminToGroupAsync(groupId, userId);
        Assert.True(result);

        var adminGroupInDb = await _context.AdminGroups
            .FirstOrDefaultAsync(ag => ag.GroupId == groupId && ag.UserId == userId);
        Assert.NotNull(adminGroupInDb);
    }


    [Fact]
    public async Task AddAdminToGroupAsync_UserDoesNotExist() {
        var group = await _groupService.CreateAsync("group1");
        Assert.NotEqual(group, Guid.Empty);
        var adminGroup = await _relationshipService.AddAdminToGroupAsync(group, "ThisIsAUserId");
        Assert.False(adminGroup);
    }

    [Fact]
    public async Task AddAdminToGroupAsync_GroupDoesNotExist() {
        var user = _userService.CreateAsync("user1", "test@mail.net", "P@ssw0rd1!");
        Assert.NotNull(user);
        var adminGroup = await _relationshipService.AddAdminToGroupAsync(Guid.NewGuid(), user.ToString());
        Assert.False(adminGroup);
    }

    [Fact]
    public async Task AddAdminToGroupAsync_RelationshipAlreadyExists() {
        var group = await _groupService.CreateAsync("group1");
        Assert.NotEqual(group, Guid.Empty);
        var user = await _userService.CreateAsync("user1", "email@test.com", "P@ssw0rd1!");
        Assert.NotNull(user);

        var adminGroup = await _relationshipService.AddAdminToGroupAsync(group, user);
        Assert.True(adminGroup);

        var secondAdminGroup = await _relationshipService.AddAdminToGroupAsync(group, user);
        Assert.False(secondAdminGroup);
    }


    /****************************/


    [Fact]
    public async Task GetAllAdminsInGroupAsync_GetsAllAdminsInGroup() {
        var group = await _groupService.CreateAsync("group1");
        var user1 = await _userService.CreateAsync("user1", "email@test.com", "P@ssw0rd1!");
        var user2 = await _userService.CreateAsync("user2", "email2@test.com", "P@ssw0rd25!");
        var user3 = await _userService.CreateAsync("user3", "email3@test.com", "P@ssw01rd3!");

        await _relationshipService.AddAdminToGroupAsync(group, user1);
        await _relationshipService.AddAdminToGroupAsync(group, user2);

        var getAdmins = await _relationshipService.GetAllAdminsInGroupAsync(group);
        Assert.NotEmpty(getAdmins);
        Assert.Equal(2, getAdmins.Count);
        Assert.Contains(getAdmins, u => u.Id == user1);
        Assert.Contains(getAdmins, u => u.Id == user2);
        Assert.DoesNotContain(getAdmins, u => u.Id == user3);
    }

    [Fact]
    public async Task GetAllAdminsInGroupAsync_NoAdminsInGroup() {
        var group = await _groupService.CreateAsync("group1");
        var getAdmins = await _relationshipService.GetAllAdminsInGroupAsync(group);
        Assert.Empty(getAdmins);
    }


    /****************************/


    [Fact]
    public async Task GetAllGroupsWhereUserIsAdminAsync_GetsAllGroupsWhereUserIsAdmin() {
        var user = await _userService.CreateAsync("user1", "email@test.com", "P@ssw0rd1!");
        var user2 = await _userService.CreateAsync("user2", "email2@test.com", "P@ssw0rd25!");
        var group1 = await _groupService.CreateAsync("group1");
        var group2 = await _groupService.CreateAsync("group2");
        var group3 = await _groupService.CreateAsync("group3");

        await _relationshipService.AddAdminToGroupAsync(group1, user);
        await _relationshipService.AddAdminToGroupAsync(group2, user);

        await _relationshipService.AddAdminToGroupAsync(group3, user2);

        var getAdmins = await _relationshipService.GetAllGroupsWhereUserIsAdminAsync(user);
        Assert.NotEmpty(getAdmins);
        Assert.Equal(2, getAdmins.Count);
        Assert.Contains(getAdmins, g => g.GroupId == group1);
        Assert.Contains(getAdmins, g => g.GroupId == group2);
        Assert.DoesNotContain(getAdmins, g => g.GroupId == group3);
    }

    [Fact]
    public async Task GetAllGroupsWhereUserIsAdminAsync_UserIsNotAdminInAnyGroup() {
        var user = await _userService.CreateAsync("user1", "email@test.com", "P@ssw0rd1!");
        var user2 = await _userService.CreateAsync("user2", "email2@test.com", "P@ssw0rd25!");
        var group = await _groupService.CreateAsync("group1");

        await _relationshipService.AddAdminToGroupAsync(group, user2);

        var getAdmins = await _relationshipService.GetAllGroupsWhereUserIsAdminAsync(user);
        Assert.Empty(getAdmins);
    }


    /****************************/


    [Fact]
    public async Task RemoveAdminFromGroupAsync_RemovesAdminFromGroup() {
        var groupId = await _groupService.CreateAsync("group1");
        var userId = await _userService.CreateAsync("user1", "email@test.com", "P@ssw0rd1!");
        var result = await _relationshipService.AddAdminToGroupAsync(groupId, userId);

        var adminsInGroup = await _relationshipService.GetAllAdminsInGroupAsync(groupId);
        Assert.NotEmpty(adminsInGroup);

        var removeAdminFromGroup = await _relationshipService.RemoveAdminFromGroupAsync(groupId, userId);
        Assert.True(removeAdminFromGroup);

        adminsInGroup = await _relationshipService.GetAllAdminsInGroupAsync(groupId);
        Assert.Empty(adminsInGroup);
    }

    [Fact]
    public async Task RemoveAdminFromGroupAsync_AdminDoesNotExistInGroup() {
        var removeAdminFromGroup =
            await _relationshipService.RemoveAdminFromGroupAsync(Guid.NewGuid(), "ThisIsAUserId");
        Assert.False(removeAdminFromGroup);
    }


    /*********************************/
    /*********  ArduinoGroup  ********/
    /*********************************/


    [Fact]
    public async Task AddArduinoToGroupAsync_AddsArduinoToGroup() {
        var groupId = await _groupService.CreateAsync("group1");
        var arduinoId = await _arduinoService.CreateAsync("adruino1", "Description here");
        var arduinoGroup = await _relationshipService.AddArduinoToGroupAsync(groupId, arduinoId);

        Assert.True(arduinoGroup);

        var arduinoGroupInDb = await _context.ArduinoGroups
            .FirstOrDefaultAsync(ag => ag.GroupId == groupId && ag.ArduinoId == arduinoId);
        Assert.NotNull(arduinoGroupInDb);
    }


    [Fact]
    public async Task AddArduinoToGroupAsync_ArduinoDoesNotExist() {
        var group = await _groupService.CreateAsync("group1");
        var arduinoGroup = await _relationshipService.AddArduinoToGroupAsync(group, Guid.NewGuid());
        Assert.False(arduinoGroup);
    }

    [Fact]
    public async Task AddArduinoToGroupAsync_GroupDoesNotExist() {
        var arduino = await _arduinoService.CreateAsync("adruino1", "Description here");
        var arduinoGroup = await _relationshipService.AddArduinoToGroupAsync(Guid.NewGuid(), arduino);
        Assert.False(arduinoGroup);
    }

    [Fact]
    public async Task AddArduinoToGroupAsync_RelationshipAlreadyExists() {
        var group = await _groupService.CreateAsync("group1");
        var arduino = await _arduinoService.CreateAsync("adruino1", "Description here");
        var arduinoGroup = await _relationshipService.AddArduinoToGroupAsync(group, arduino);
        Assert.True(arduinoGroup);

        var secondArduinoGroup = await _relationshipService.AddArduinoToGroupAsync(group, arduino);
        Assert.False(secondArduinoGroup);
    }


    /****************************/


    [Fact]
    public async Task GetAllArduinosInGroup_GetsAllArduinosInGroup() {
        var group = await _groupService.CreateAsync("group1");
        var arduino1 = await _arduinoService.CreateAsync("adruino1", "Description here");
        var arduino2 = await _arduinoService.CreateAsync("adruino2", "Description here");
        var arduino3 = await _arduinoService.CreateAsync("adruino3", "Description here");

        await _relationshipService.AddArduinoToGroupAsync(group, arduino1);
        await _relationshipService.AddArduinoToGroupAsync(group, arduino2);

        var getArduinos = await _relationshipService.GetAllArduinosInGroup(group);
        Assert.NotEmpty(getArduinos);
        Assert.Equal(2, getArduinos.Count);
        Assert.Contains(getArduinos, a => a.ArduinoId == arduino1);
        Assert.Contains(getArduinos, a => a.ArduinoId == arduino2);
        Assert.DoesNotContain(getArduinos, a => a.ArduinoId == arduino3);
    }

    [Fact]
    public async Task GetAllArduinosInGroupAsync_NoArduinosInGroup() {
        var group = await _groupService.CreateAsync("group1");
        var getArduinos = await _relationshipService.GetAllArduinosInGroup(group);
        Assert.Empty(getArduinos);
    }


    /****************************/


    [Fact]
    public async Task GetAllGroupsWhereArduinoIsIncludedAsync_GetsAllGroupsWhereArduinoIsIncluded() {
        var arduino1 = await _arduinoService.CreateAsync("adruino1", "Description here");
        var arduino2 = await _arduinoService.CreateAsync("adruino2", "Description here");
        var group1 = await _groupService.CreateAsync("group1");
        var group2 = await _groupService.CreateAsync("group2");
        var group3 = await _groupService.CreateAsync("group3");

        await _relationshipService.AddArduinoToGroupAsync(group1, arduino1);
        await _relationshipService.AddArduinoToGroupAsync(group2, arduino1);

        await _relationshipService.AddArduinoToGroupAsync(group3, arduino2);

        var getGroups = await _relationshipService.GetAllGroupsWhereArduinoIsIncludedAsync(arduino1);
        Assert.NotEmpty(getGroups);
        Assert.Equal(2, getGroups.Count);
        Assert.Contains(getGroups, g => g.GroupId == group1);
        Assert.Contains(getGroups, g => g.GroupId == group2);
        Assert.DoesNotContain(getGroups, g => g.GroupId == group3);
    }

    [Fact]
    public async Task GetAllGroupsWhereArduinoIsIncludedAsync_ArduinoIsNotInAnyGroup() {
        var arduino1 = await _arduinoService.CreateAsync("adruino1", "Description here");
        var arduino2 = await _arduinoService.CreateAsync("adruino2", "Description here");
        var group = await _groupService.CreateAsync("group1");

        await _relationshipService.AddArduinoToGroupAsync(group, arduino2);

        var getGroups = await _relationshipService.GetAllGroupsWhereArduinoIsIncludedAsync(arduino1);
        Assert.Empty(getGroups);
    }


    /****************************/


    [Fact]
    public async Task RemoveArduinoFromGroupAsync_RemovesArduinoFromGroup() {
        var groupId = await _groupService.CreateAsync("group1");
        var arduinoId = await _arduinoService.CreateAsync("adruino1", "Description here");
        await _relationshipService.AddArduinoToGroupAsync(groupId, arduinoId);

        var arduinosInGroup = await _relationshipService.GetAllArduinosInGroup(groupId);
        Assert.NotEmpty(arduinosInGroup);

        var removeArduinoFromGroup = await _relationshipService.RemoveArduinoFromGroupAsync(groupId, arduinoId);
        Assert.True(removeArduinoFromGroup);

        arduinosInGroup = await _relationshipService.GetAllArduinosInGroup(groupId);
        Assert.Empty(arduinosInGroup);
    }

    [Fact]
    public async Task RemoveArduinoFromGroupAsync_ArduinoDoesNotExistInGroup() {
        var removeArduinoFromGroup =
            await _relationshipService.RemoveArduinoFromGroupAsync(Guid.NewGuid(), Guid.NewGuid());
        Assert.False(removeArduinoFromGroup);
    }


    /*********************************/
    /*********+  GroupUser  ********++/
    /*********************************/


    [Fact]
    public async Task AddUserToGroupAsync_AddsUserToGroup() {
        var groupId = await _groupService.CreateAsync("group1");
        var userId = await _userService.CreateAsync("user1", "email@test.com", "P@ssw0rd1!");
        var groupUser = await _relationshipService.AddUserToGroupAsync(groupId, userId);

        Assert.True(groupUser);

        var groupUserInDb = await _context.GroupUsers
            .FirstOrDefaultAsync(ag => ag.GroupId == groupId && ag.UserId == userId);
        Assert.NotNull(groupUserInDb);
    }


    [Fact]
    public async Task AddUserToGroupAsync_UserDoesNotExist() {
        var group = await _groupService.CreateAsync("group1");
        var groupUser = await _relationshipService.AddUserToGroupAsync(group, "ThisIsAUserId");
        Assert.False(groupUser);
    }

    [Fact]
    public async Task AddUserToGroupAsync_GroupDoesNotExist() {
        var user = _userService.CreateAsync("user1", "test@mail.net", "P@ssw0rd1!");
        var groupUser = await _relationshipService.AddUserToGroupAsync(Guid.NewGuid(), user.ToString());
        Assert.False(groupUser);
    }

    [Fact]
    public async Task AddUserToGroupAsync_RelationshipAlreadyExists() {
        var group = await _groupService.CreateAsync("group1");
        var user = await _userService.CreateAsync("user1", "email@test.com", "P@ssw0rd1!");
        var groupUser = await _relationshipService.AddUserToGroupAsync(group, user);
        Assert.True(groupUser);

        var secondGroupUser = await _relationshipService.AddUserToGroupAsync(group, user);
        Assert.False(secondGroupUser);
    }


    /****************************/


    [Fact]
    public async Task GetAllUsersInGroupAsync_GetsAllUsersInGroup() {
        var group = await _groupService.CreateAsync("group1");
        var user1 = await _userService.CreateAsync("user1", "email@test.com", "P@ssw0rd1!");
        var user2 = await _userService.CreateAsync("user2", "email2@test.com", "P@ssw0rd25!");
        var user3 = await _userService.CreateAsync("user3", "email3@test.com", "P@ssw01rd3!");

        await _relationshipService.AddUserToGroupAsync(group, user1);
        await _relationshipService.AddUserToGroupAsync(group, user2);

        var getUsers = await _relationshipService.GetAllUsersInGroupAsync(group);
        Assert.NotEmpty(getUsers);
        Assert.Equal(2, getUsers.Count);
        Assert.Contains(getUsers, u => u.Id == user1);
        Assert.Contains(getUsers, u => u.Id == user2);
        Assert.DoesNotContain(getUsers, u => u.Id == user3);
    }

    [Fact]
    public async Task GetAllUsersInGroupAsync_NoUsersInGroup() {
        var group = await _groupService.CreateAsync("group1");
        var getUsers = await _relationshipService.GetAllUsersInGroupAsync(group);
        Assert.Empty(getUsers);
    }


    /****************************/


    [Fact]
    public async Task GetAllGroupsWhereUserIsIncludedAsync_GetsAllGroupsWhereUserIsIncluded() {
        var user = await _userService.CreateAsync("user1", "email@test.com", "P@ssw0rd1!");
        var user2 = await _userService.CreateAsync("user2", "email2@test.com", "P@ssw0rd25!");
        var group1 = await _groupService.CreateAsync("group1");
        var group2 = await _groupService.CreateAsync("group2");
        var group3 = await _groupService.CreateAsync("group3");

        await _relationshipService.AddUserToGroupAsync(group1, user);
        await _relationshipService.AddUserToGroupAsync(group2, user);

        await _relationshipService.AddUserToGroupAsync(group3, user2);

        var getUsers = await _relationshipService.GetAllGroupsWhereUserIsIncludedAsync(user);
        Assert.NotEmpty(getUsers);
        Assert.Equal(2, getUsers.Count);
        Assert.Contains(getUsers, g => g.GroupId == group1);
        Assert.Contains(getUsers, g => g.GroupId == group2);
        Assert.DoesNotContain(getUsers, g => g.GroupId == group3);
    }

    [Fact]
    public async Task GetAllGroupsWhereUserIsIncludedAsync_UserIsNotInAnyGroup() {
        var user = await _userService.CreateAsync("user1", "email@test.com", "P@ssw0rd1!");
        var user2 = await _userService.CreateAsync("user2", "email2@test.com", "P@ssw0rd25!");
        var group = await _groupService.CreateAsync("group1");

        await _relationshipService.AddUserToGroupAsync(group, user2);

        var getUsers = await _relationshipService.GetAllGroupsWhereUserIsIncludedAsync(user);
        Assert.Empty(getUsers);
    }


    /****************************/


    [Fact]
    public async Task RemoveUserFromGroupAsync_RemovesUserFromGroup() {
        var groupId = await _groupService.CreateAsync("group1");
        var userId = await _userService.CreateAsync("user1", "email@test.com", "P@ssw0rd1!");
        await _relationshipService.AddUserToGroupAsync(groupId, userId);

        var usersInGroup = await _relationshipService.GetAllUsersInGroupAsync(groupId);
        Assert.NotEmpty(usersInGroup);

        var removeUserFromGroup = await _relationshipService.RemoveUserFromGroupAsync(groupId, userId);
        Assert.True(removeUserFromGroup);

        usersInGroup = await _relationshipService.GetAllUsersInGroupAsync(groupId);
        Assert.Empty(usersInGroup);
    }

    [Fact]
    public async Task RemoveUserFromGroupAsync_UserDoesNotExistInGroup() {
        var removeUserFromGroup =
            await _relationshipService.RemoveUserFromGroupAsync(Guid.NewGuid(), "ThisIsAUserId");
        Assert.False(removeUserFromGroup);
    }
}