using Dapper;
using System.Data;
using XpressLearn.Core.Interfaces;
using XpressLearn.Infrastructure.Data;

namespace XpressLearn.Infrastructure.Repositories
{
    public class AnalyticsRepository : IAnalyticsRepository
    {
        private readonly IDbConnectionFactory _db;

        public AnalyticsRepository(IDbConnectionFactory db) => _db = db;

        public async Task<IEnumerable<LeaderboardEntry>> GetLeaderboardAsync()
        {
            using var conn = _db.CreateConnection();
            var rows = await conn.QueryAsync(
                "sp_GetCategoryLeaderboard",
                commandType: CommandType.StoredProcedure);

            return rows.Select(r => new LeaderboardEntry(
                CategoryId: (int)r.CategoryId,
                CategoryName: (string)r.CategoryName,
                UserId: (int)r.UserId,
                UserFullName: (string)r.UserFullName,
                CourseId: (int)r.CourseId,
                CourseTitle: (string)r.CourseTitle,
                HighestScore: (decimal)r.HighestScore,
                AchievedAt: (DateTime)r.AchievedAt));
        }

        public async Task<StatsEntry> GetStatsAsync()
        {
            using var conn = _db.CreateConnection();
            var r = await conn.QueryFirstAsync(
                "sp_GetOverallStats",
                commandType: CommandType.StoredProcedure);

            return new StatsEntry(
                TotalUsers: (int)r.TotalUsers,
                TotalCourses: (int)r.TotalCourses,
                TotalAttempts: (int)r.TotalAttempts,
                OverallAverageScore: (double)r.OverallAverageScore,
                TotalCompletions: (int)r.TotalCompletions);
        }
    }
}