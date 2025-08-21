using BlazorWebApp.Services.Interfaces;


namespace BlazorWebApp.Services.Implementations;

public interface INavService {
    bool IsInitialized();
    bool IsLoading();
    List<Guid> GetGroupGuids();
    Task<List<Guid>> LoadNavMenuAsync(IRelationshipService relationshipService, string userId);
}

public class NavService : INavService {
    private List<Guid> _groupIds = [];
    private bool _isInitialized;
    private bool _isLoading = true;

    public bool IsInitialized() {
        return _isInitialized;
    }

    public bool IsLoading() {
        return _isLoading;
    }

    public List<Guid> GetGroupGuids() {
        return _groupIds;
    }

    public async Task<List<Guid>> LoadNavMenuAsync(IRelationshipService relationshipService, string userId) {
        if (_isInitialized) return _groupIds;

        var result = await relationshipService.GetAllGroupsWhereUserIsIncludedAsync(userId);
        _groupIds = result.Select(g => g.GroupId).ToList();
        // --- for dev:
        _groupIds.Add(new Guid(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1));
        _groupIds.Add(new Guid(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2));
        _groupIds.Add(new Guid(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3));
        // ---
        _isInitialized = true;
        _isLoading = false;
        return _groupIds;
    }
}