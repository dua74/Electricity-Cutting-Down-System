using CuttingPortalApi.Models;

namespace CuttingPortalApi.Services
{
    public interface INetworkService
    {
        Task<IEnumerable<NetworkNode>> GetChildrenAsync(int? parentKey);
    }
}
