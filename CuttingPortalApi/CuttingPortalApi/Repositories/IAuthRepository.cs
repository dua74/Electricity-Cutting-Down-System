using CuttingPortalApi.Models;

namespace CuttingPortalApi.Repositories
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByUsernameAsync(string username);
    }
}
