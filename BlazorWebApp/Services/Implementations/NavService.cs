using BlazorWebApp.Data.Entities;
using BlazorWebApp.Services.Interfaces;


namespace BlazorWebApp.Services.Implementations;

public class NavService : INavService {
    private List<Group> _groups = [];
    private bool _isInitialized;

    public bool IsInitialized() {
        return _isInitialized;
    }

    public List<Group> GetGroups() {
        return _groups;
    }

    public async Task<List<Group>> LoadNavMenuAsync(IRelationshipService relationshipService, string userId) {
        if (_isInitialized) return _groups;
        Console.WriteLine();
        Console.WriteLine("Pre getallgroups");
        _groups = await relationshipService.GetAllGroupsWhereUserIsIncludedAsync(userId);
        Console.WriteLine("Post getallgroups");
        _isInitialized = true;
        return _groups;
    }
}