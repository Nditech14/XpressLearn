using XpressLearn.Core.DTOs.UserDtos.Requests;
using XpressLearn.Core.Response;

namespace XpressLearn.Application.Services
{
    public interface IUserService
    {
        Task<ApiResponse<UserResponse>> CreateAsync(CreateUserRequest request);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<UserResponse>>> GetAllAsync();
        Task<ApiResponse<UserResponse>> GetByIdAsync(int id);
        Task<ApiResponse<UserResponse>> UpdateAsync(int id, UpdateUserRequest request);
    }
}