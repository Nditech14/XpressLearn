using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XpressLearn.Domain.Entities;

namespace XpressLearn.Core.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<int> CreateAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
 


    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
    }

    public interface ICourseRepository : IGenericRepository<Course>
    {
        Task<IEnumerable<Course>> GetPagedAsync(int page, int pageSize);
        Task<int> GetTotalCountAsync();
        Task<IEnumerable<Category>> GetCategoriesAsync();
    }

    public interface IAttemptRepository : IGenericRepository<Attempt>
    {
        Task<IEnumerable<Attempt>> GetPagedAsync(int page, int pageSize);
        Task<IEnumerable<Attempt>> GetByUserAsync(int userId);
        Task<IEnumerable<Attempt>> GetByCourseAsync(int courseId);
        Task<int> GetTotalCountAsync();
    }

    public interface IAnalyticsRepository
    {
        Task<IEnumerable<LeaderboardEntry>> GetLeaderboardAsync();
        Task<StatsEntry> GetStatsAsync();
    }

  
    public record LeaderboardEntry(
        int CategoryId, string CategoryName,
        int UserId, string UserFullName,
        int CourseId, string CourseTitle,
        decimal HighestScore, DateTime AchievedAt);

    public record StatsEntry(
        int TotalUsers, int TotalCourses,
        int TotalAttempts, double OverallAverageScore, int TotalCompletions);
}
