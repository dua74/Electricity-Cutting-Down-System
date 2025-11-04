using System.Data;
using CuttingPortalApi.Models;
using Dapper;

namespace CuttingPortalApi.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly IDbConnection _db;

     
        public AuthRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            var sql = "SELECT * FROM Users WHERE Name = @Username";

            return await _db.QueryFirstOrDefaultAsync<User>(sql, new { Username = username });
        }
    }

    
}
