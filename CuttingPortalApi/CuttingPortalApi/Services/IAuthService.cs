using CuttingPortalApi.Models;

namespace CuttingPortalApi.Services
{
    public interface IAuthService
    {
        Task<User?> LoginAsync(LoginRequest loginRequest);
    }
}
