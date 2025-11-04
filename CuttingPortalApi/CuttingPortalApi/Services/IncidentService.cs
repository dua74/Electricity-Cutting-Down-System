using CuttingPortalApi.Models;
using CuttingPortalApi.Repositories;

namespace CuttingPortalApi.Services
{
    public class IncidentService:IIncidentService
    {
        private readonly IIncidentRepository _incidentRepository;
        private readonly IAuthRepository _authRepository;


        public IncidentService(
            IIncidentRepository incidentRepository,
            IAuthRepository authRepository)
        {
            _incidentRepository = incidentRepository;
            _authRepository = authRepository; 
        }

      

        public async Task<IEnumerable<IgnoredIncident>> GetIgnoredIncidentsAsync()
        {
            return await _incidentRepository.GetIgnoredIncidentsAsync();
        }

        public async Task DeleteIgnoredIncidentAsync(int id)
        {
            await _incidentRepository.DeleteIgnoredIncidentAsync(id);
        }



        public async Task AddManualIncidentAsync(AddManualIncidentRequest request)
        {
            
            var manualUser = await _authRepository.GetUserByUsernameAsync("Manual");

            if (manualUser == null)
            {
                throw new InvalidOperationException("Critical Error: 'Manual' user not found in database.");
            }

            await _incidentRepository.AddManualIncidentAsync(request, manualUser.User_Key);
        }



        public async Task<IEnumerable<IncidentSearchResult>> SearchIncidentsAsync(IncidentSearchRequest request)
        {
           
            return await _incidentRepository.SearchIncidentsAsync(request);
        }
    }
}
    

