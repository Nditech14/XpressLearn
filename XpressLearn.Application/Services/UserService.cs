using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XpressLearn.Core.DTOs.UserDtos.Requests;
using XpressLearn.Core.Interfaces;
using XpressLearn.Core.Response;
using XpressLearn.Domain.Entities;

namespace XpressLearn.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;

        public UserService(IUserRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<ApiResponse<IEnumerable<UserResponse>>> GetAllAsync()
        {
            var users = await _repo.GetAllAsync();
            return ApiResponse<IEnumerable<UserResponse>>.Ok(_mapper.Map<IEnumerable<UserResponse>>(users));
        }

        public async Task<ApiResponse<UserResponse>> GetByIdAsync(int id)
        {
            var user = await _repo.GetByIdAsync(id);
            return user is null
                ? ApiResponse<UserResponse>.Fail("User not found.", 404)
                : ApiResponse<UserResponse>.Ok(_mapper.Map<UserResponse>(user));
        }

        public async Task<ApiResponse<UserResponse>> CreateAsync(CreateUserRequest request)
        {
            if (await _repo.EmailExistsAsync(request.Email))
                return ApiResponse<UserResponse>.Fail($"Email '{request.Email}' is already in use.");

            var user = _mapper.Map<User>(request);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var id = await _repo.CreateAsync(user);
            user.Id = id;

            return ApiResponse<UserResponse>.Created(_mapper.Map<UserResponse>(user));
        }

        public async Task<ApiResponse<UserResponse>> UpdateAsync(int id, UpdateUserRequest request)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user is null) return ApiResponse<UserResponse>.Fail("User not found.", 404);

            if (request.FirstName is not null) user.FirstName = request.FirstName;
            if (request.LastName is not null) user.LastName = request.LastName;
            if (request.Bio is not null) user.Bio = request.Bio;
            if (request.IsActive.HasValue) user.IsActive = request.IsActive.Value;
            user.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(user);
            return ApiResponse<UserResponse>.Ok(_mapper.Map<UserResponse>(user));
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            if (!await _repo.ExistsAsync(id))
                return ApiResponse<bool>.Fail("User not found.", 404);

            await _repo.DeleteAsync(id);
            return ApiResponse<bool>.Ok(true, "User deleted.");
        }
    }
}
