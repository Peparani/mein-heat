using BlazorWebApp.Data.Entities;


namespace BlazorWebApp.Services.Interfaces;

public interface INavService {
    bool IsInitialized();
    List<Group> GetGroups();
    Task<List<Group>> LoadNavMenuAsync(IRelationshipService relationshipService, string userId);
}