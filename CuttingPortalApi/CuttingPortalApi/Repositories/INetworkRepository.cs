using CuttingPortalApi.Models;

namespace CuttingPortalApi.Repositories
{
    public interface INetworkRepository
    {
        
        Task<IEnumerable<NetworkNode>> GetChildrenAsync(int? parentKey);
    }
}
