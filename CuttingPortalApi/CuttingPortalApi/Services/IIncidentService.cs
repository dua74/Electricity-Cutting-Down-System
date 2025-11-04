using CuttingPortalApi.Models;

namespace CuttingPortalApi.Services
{
    public interface IIncidentService
    {
        Task<IEnumerable<IgnoredIncident>> GetIgnoredIncidentsAsync();
        Task DeleteIgnoredIncidentAsync(int id);

        Task AddManualIncidentAsync(AddManualIncidentRequest request);

        Task<IEnumerable<IncidentSearchResult>> SearchIncidentsAsync(IncidentSearchRequest request);

    }
}
