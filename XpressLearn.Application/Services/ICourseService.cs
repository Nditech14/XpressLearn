using Microsoft.AspNetCore.Http;
using XpressLearn.Core.DTOs.UserDtos.Requests;
using XpressLearn.Core.DTOs.UserDtos.Response;
using XpressLearn.Core.Response;

namespace XpressLearn.Application.Services
{
    public interface ICourseService
    {
        Task<ApiResponse<CourseResponse>> CreateAsync(CreateCourseRequest request, IFormFile? thumbnail, IFormFile? resourceFile);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<PagedResponse<CourseResponse>>> GetAllAsync(int page, int pageSize);
        Task<ApiResponse<CourseResponse>> GetByIdAsync(int id);
        Task<ApiResponse<IEnumerable<CategoryResponse>>> GetCategoriesAsync();
        Task<ApiResponse<CourseResponse>> UpdateAsync(int id, UpdateCourseRequest request, IFormFile? thumbnail, IFormFile? resourceFile);
    }
}