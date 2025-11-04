using System.Data;
using CuttingPortalApi.Models;
using Dapper;
namespace CuttingPortalApi.Repositories
{
    public class NetworkRepository : INetworkRepository
    {
        private readonly IDbConnection _db;

        public NetworkRepository(IDbConnection db)
        {
            _db = db;
        }

      
        public async Task<IEnumerable<NetworkNode>> GetChildrenAsync(int? parentKey)
        {
            var parameters = new { NetworkElementKey = parentKey };

            return await _db.QueryAsync<NetworkNode>(
                "sp_GetNetworkChildren", 
                parameters,              
                commandType: CommandType.StoredProcedure 
            );
        }
    
    
    }
}
