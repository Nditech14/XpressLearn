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
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        public CourseRepository(IDbConnectionFactory db) : base(db) { }

        protected override string TableName => "Courses";
        protected override string SpGetAll => "sp_GetAllCourses";
        protected override string SpGetById => "sp_GetCourseById";
        protected override string SpCreate => "sp_CreateCourse";
        protected override string SpUpdate => "sp_UpdateCourse";
        protected override string SpDelete => "sp_DeleteCourse";

        protected override object CreateParams(Course c) => new
        {
            c.Title,
            c.Description,
            c.CategoryId,
            c.InstructorId,
            c.ThumbnailUrl,
            c.ResourceFileUrl,
            c.Price,
            c.DurationMinutes,
            Status = (int)c.Status
        };

        protected override object UpdateParams(Course c) => new
        {
            c.Id,
            c.Title,
            c.Description,
            c.CategoryId,
            c.ThumbnailUrl,
            c.ResourceFileUrl,
            c.Price,
            c.DurationMinutes,
            Status = (int)c.Status,
            UpdatedAt = DateTime.UtcNow
        };

        public async Task<IEnumerable<Course>> GetPagedAsync(int page, int pageSize)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Course>(
                "sp_GetAllCourses", new { PageNumber = page, PageSize = pageSize },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> GetTotalCountAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM Courses");
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Category>(
                "sp_GetAllCategories",
                commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}

