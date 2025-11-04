using CuttingPortalApi.Models;
using CuttingPortalApi.Repositories;

namespace CuttingPortalApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;

        public AuthService(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

   
        public async Task<User?> LoginAsync(LoginRequest loginRequest)
        {
            var user = await _authRepository.GetUserByUsernameAsync(loginRequest.Username);

           
            if (user == null || user.Password != loginRequest.Password)
            {
           
                return null;
            }

            return user;
        }
    }

}
