using CuttingPortalApi.Models;

namespace CuttingPortalApi.Repositories
{
    public interface IIncidentRepository
    {
        Task<IEnumerable<IgnoredIncident>> GetIgnoredIncidentsAsync();

     
        Task DeleteIgnoredIncidentAsync(int id);

        Task AddManualIncidentAsync(AddManualIncidentRequest request, int manualUserKey);

        Task<IEnumerable<IncidentSearchResult>> SearchIncidentsAsync(IncidentSearchRequest request);
    }
}
