using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XpressLearn.Core.DTOs.UserDtos.Requests;
using XpressLearn.Core.DTOs.UserDtos.Response;
using XpressLearn.Core.Interfaces;
using XpressLearn.Core.Response;
using XpressLearn.Domain.Entities;

namespace XpressLearn.Application.Services
{
    public class AttemptService : IAttemptService
    {
        private readonly IAttemptRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly ICourseRepository _courseRepo;
        private readonly IMapper _mapper;

        public AttemptService(IAttemptRepository repo, IUserRepository userRepo,
                              ICourseRepository courseRepo, IMapper mapper)
        {
            _repo = repo;
            _userRepo = userRepo;
            _courseRepo = courseRepo;
            _mapper = mapper;
        }

        public async Task<ApiResponse<PagedResponse<AttemptResponse>>> GetAllAsync(int page, int pageSize)
        {
            var attempts = await _repo.GetPagedAsync(page, pageSize);
            var total = await _repo.GetTotalCountAsync();

            var paged = new PagedResponse<AttemptResponse>
            {
                Data = _mapper.Map<IEnumerable<AttemptResponse>>(attempts),
                TotalCount = total,
                PageNumber = page,
                PageSize = pageSize
            };
            return ApiResponse<PagedResponse<AttemptResponse>>.Ok(paged);
        }

        public async Task<ApiResponse<AttemptResponse>> GetByIdAsync(int id)
        {
            var attempt = await _repo.GetByIdAsync(id);
            return attempt is null
                ? ApiResponse<AttemptResponse>.Fail("Attempt not found.", 404)
                : ApiResponse<AttemptResponse>.Ok(_mapper.Map<AttemptResponse>(attempt));
        }

        public async Task<ApiResponse<IEnumerable<AttemptResponse>>> GetByUserAsync(int userId)
        {
            if (!await _userRepo.ExistsAsync(userId))
                return ApiResponse<IEnumerable<AttemptResponse>>.Fail("User not found.", 404);

            var attempts = await _repo.GetByUserAsync(userId);
            return ApiResponse<IEnumerable<AttemptResponse>>.Ok(_mapper.Map<IEnumerable<AttemptResponse>>(attempts));
        }

        public async Task<ApiResponse<IEnumerable<AttemptResponse>>> GetByCourseAsync(int courseId)
        {
            if (!await _courseRepo.ExistsAsync(courseId))
                return ApiResponse<IEnumerable<AttemptResponse>>.Fail("Course not found.", 404);

            var attempts = await _repo.GetByCourseAsync(courseId);
            return ApiResponse<IEnumerable<AttemptResponse>>.Ok(_mapper.Map<IEnumerable<AttemptResponse>>(attempts));
        }

        public async Task<ApiResponse<AttemptResponse>> CreateAsync(CreateAttemptRequest request)
        {
            if (!await _userRepo.ExistsAsync(request.UserId))
                return ApiResponse<AttemptResponse>.Fail("User not found.");

            if (!await _courseRepo.ExistsAsync(request.CourseId))
                return ApiResponse<AttemptResponse>.Fail("Course not found.");

            var attempt = new Attempt
            {
                UserId = request.UserId,
                CourseId = request.CourseId,
                StartedAt = DateTime.UtcNow,
                LastAccessedAt = DateTime.UtcNow
            };

            var id = await _repo.CreateAsync(attempt);
            attempt.Id = id;

            // Re-fetch so JOINed fields (UserName, CourseTitle) are populated
            var created = await _repo.GetByIdAsync(id);
            return ApiResponse<AttemptResponse>.Created(_mapper.Map<AttemptResponse>(created!));
        }

        public async Task<ApiResponse<AttemptResponse>> UpdateProgressAsync(int id, UpdateAttemptRequest request)
        {
            var attempt = await _repo.GetByIdAsync(id);
            if (attempt is null) return ApiResponse<AttemptResponse>.Fail("Attempt not found.", 404);

            if (request.Score.HasValue) attempt.Score = request.Score.Value;
            if (request.ProgressPercent.HasValue) attempt.ProgressPercent = request.ProgressPercent.Value;
            if (request.IsCompleted.HasValue)
            {
                attempt.IsCompleted = request.IsCompleted.Value;
                if (attempt.IsCompleted && attempt.CompletedAt is null)
                    attempt.CompletedAt = DateTime.UtcNow;
            }
            attempt.LastAccessedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(attempt);
            return ApiResponse<AttemptResponse>.Ok(_mapper.Map<AttemptResponse>(attempt));
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            if (!await _repo.ExistsAsync(id))
                return ApiResponse<bool>.Fail("Attempt not found.", 404);

            await _repo.DeleteAsync(id);
            return ApiResponse<bool>.Ok(true, "Attempt deleted.");
        }
    }
}
