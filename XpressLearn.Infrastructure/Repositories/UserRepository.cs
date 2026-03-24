using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XpressLearn.Core.Interfaces;
using XpressLearn.Domain.Entities;
using XpressLearn.Infrastructure.Data;

namespace XpressLearn.Infrastructure.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(IDbConnectionFactory db) : base(db) { }

        protected override string TableName => "Users";
        protected override string SpGetAll => "sp_GetAllUsers";
        protected override string SpGetById => "sp_GetUserById";
        protected override string SpCreate => "sp_CreateUser";
        protected override string SpUpdate => "sp_UpdateUser";
        protected override string SpDelete => "sp_DeleteUser";

        protected override object CreateParams(User u) => new
        {
            u.FirstName,
            u.LastName,
            u.Email,
            u.PasswordHash,
            Role = (int)u.Role,
            u.AvatarUrl,
            u.Bio
        };

        protected override object UpdateParams(User u) => new
        {
            u.Id,
            u.FirstName,
            u.LastName,
            u.Bio,
            u.AvatarUrl,
            u.IsActive
        };

        public async Task<User?> GetByEmailAsync(string email)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<User>(
                "sp_GetUserByEmail", new { Email = email },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            using var conn = _db.CreateConnection();
            var count = await conn.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM Users WHERE Email = @Email", new { Email = email });
            return count > 0;
        }
    }

}   
