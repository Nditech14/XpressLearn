using XpressLearn.Core.DTOs.UserDtos.Requests;
using XpressLearn.Core.DTOs.UserDtos.Response;
using XpressLearn.Core.Response;

namespace XpressLearn.Application.Services
{
    public interface IAttemptService
    {
        Task<ApiResponse<AttemptResponse>> CreateAsync(CreateAttemptRequest request);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<PagedResponse<AttemptResponse>>> GetAllAsync(int page, int pageSize);
        Task<ApiResponse<IEnumerable<AttemptResponse>>> GetByCourseAsync(int courseId);
        Task<ApiResponse<AttemptResponse>> GetByIdAsync(int id);
        Task<ApiResponse<IEnumerable<AttemptResponse>>> GetByUserAsync(int userId);
        Task<ApiResponse<AttemptResponse>> UpdateProgressAsync(int id, UpdateAttemptRequest request);
    }
}