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
    public class AttemptRepository : GenericRepository<Attempt>, IAttemptRepository
    {
        public AttemptRepository(IDbConnectionFactory db) : base(db) { }

        protected override string TableName => "Attempts";
        protected override string SpGetAll => "sp_GetAllAttempts";
        protected override string SpGetById => "sp_GetAttemptById";
        protected override string SpCreate => "sp_CreateAttempt";
        protected override string SpUpdate => "sp_UpdateAttempt";
        protected override string SpDelete => "sp_DeleteAttempt";

        protected override object CreateParams(Attempt a) => new
        {
            a.UserId,
            a.CourseId,
            a.Score,
            a.ProgressPercent,
            a.IsCompleted,
            a.StartedAt,
            a.LastAccessedAt
        };

        protected override object UpdateParams(Attempt a) => new
        {
            a.Id,
            a.Score,
            a.ProgressPercent,
            a.IsCompleted,
            a.CompletedAt,
            LastAccessedAt = DateTime.UtcNow
        };

        public async Task<IEnumerable<Attempt>> GetPagedAsync(int page, int pageSize)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Attempt>(
                "sp_GetAllAttempts", new { PageNumber = page, PageSize = pageSize },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<Attempt>> GetByUserAsync(int userId)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Attempt>(
                "sp_GetAttemptsByUser", new { UserId = userId },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<Attempt>> GetByCourseAsync(int courseId)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Attempt>(
                "sp_GetAttemptsByCourse", new { CourseId = courseId },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> GetTotalCountAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM Attempts");
        }
    }
}
