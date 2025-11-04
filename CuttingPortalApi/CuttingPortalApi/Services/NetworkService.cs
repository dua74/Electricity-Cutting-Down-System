using CuttingPortalApi.Models;
using CuttingPortalApi.Repositories;

namespace CuttingPortalApi.Services
{
    public class NetworkService : INetworkService
    {
        private readonly INetworkRepository _networkRepository;

        public NetworkService(INetworkRepository networkRepository)
        {
            _networkRepository = networkRepository;
        }

        public async Task<IEnumerable<NetworkNode>> GetChildrenAsync(int? parentKey)
        {
            return await _networkRepository.GetChildrenAsync(parentKey);
        }
    }


}
