
using AutoMapper;
using Microsoft.AspNetCore.Http;
using XpressLearn.Core.DTOs;
using XpressLearn.Core.DTOs.UserDtos.Requests;
using XpressLearn.Core.DTOs.UserDtos.Response;
using XpressLearn.Core.Interfaces;
using XpressLearn.Core.Response;
using XpressLearn.Domain.Entities;
using XpressLearn.Domain.Enums;

namespace XpressLearn.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepo;
        private readonly IUserRepository _userRepo;
        private readonly ICloudinaryService _cloudinary;
        private readonly IMapper _mapper;

        public CourseService(
            ICourseRepository courseRepo,
            IUserRepository userRepo,
            ICloudinaryService cloudinary,
            IMapper mapper)
        {
            _courseRepo = courseRepo;
            _userRepo = userRepo;
            _cloudinary = cloudinary;
            _mapper = mapper;
        }

        // ── GET ALL (paged) ─────────────────────────────────────────
        public async Task<ApiResponse<PagedResponse<CourseResponse>>> GetAllAsync(int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;
            if (pageSize > 100) pageSize = 100;

            var courses = await _courseRepo.GetPagedAsync(page, pageSize);
            var total = await _courseRepo.GetTotalCountAsync();

            var paged = new PagedResponse<CourseResponse>
            {
                Data = _mapper.Map<IEnumerable<CourseResponse>>(courses),
                TotalCount = total,
                PageNumber = page,
                PageSize = pageSize
            };

            return ApiResponse<PagedResponse<CourseResponse>>.Ok(paged);
        }

        // ── GET BY ID ───────────────────────────────────────────────
        public async Task<ApiResponse<CourseResponse>> GetByIdAsync(int id)
        {
            var course = await _courseRepo.GetByIdAsync(id);
            if (course is null)
                return ApiResponse<CourseResponse>.Fail("Course not found.", 404);

            return ApiResponse<CourseResponse>.Ok(_mapper.Map<CourseResponse>(course));
        }

        // ── CREATE (with Cloudinary upload) ─────────────────────────
        public async Task<ApiResponse<CourseResponse>> CreateAsync(
            CreateCourseRequest request,
            IFormFile? thumbnail,
            IFormFile? resourceFile)
        {
            // Validate instructor exists
            var instructor = await _userRepo.GetByIdAsync(request.InstructorId);
            if (instructor is null)
                return ApiResponse<CourseResponse>.Fail("Instructor not found.");

            if (instructor.Role != UserRole.Instructor && instructor.Role != UserRole.Admin)
                return ApiResponse<CourseResponse>.Fail("Specified user is not an instructor or admin.");

            // Map request → entity
            var course = _mapper.Map<Course>(request);
            course.CreatedAt = DateTime.UtcNow;
            course.UpdatedAt = DateTime.UtcNow;

            // Upload thumbnail to Cloudinary
            if (thumbnail is not null)
            {
                var (success, url, error) = await _cloudinary.UploadImageAsync(thumbnail, "xpresslearn/thumbnails");
                if (!success)
                    return ApiResponse<CourseResponse>.Fail($"Thumbnail upload failed: {error}");

                course.ThumbnailUrl = url;
            }

            // Upload resource file to Cloudinary
            if (resourceFile is not null)
            {
                var (success, url, error) = await _cloudinary.UploadFileAsync(resourceFile, "xpresslearn/resources");
                if (!success)
                    return ApiResponse<CourseResponse>.Fail($"Resource file upload failed: {error}");

                course.ResourceFileUrl = url;
            }

            // Save to database
            var id = await _courseRepo.CreateAsync(course);
            course.Id = id;

            // Re-fetch so CategoryName and InstructorName are populated via JOIN
            var created = await _courseRepo.GetByIdAsync(id);

            return ApiResponse<CourseResponse>.Created(
                _mapper.Map<CourseResponse>(created!),
                "Course created successfully.");
        }

        // ── UPDATE (with optional new file uploads) ──────────────────
        public async Task<ApiResponse<CourseResponse>> UpdateAsync(
            int id,
            UpdateCourseRequest request,
            IFormFile? thumbnail,
            IFormFile? resourceFile)
        {
            var course = await _courseRepo.GetByIdAsync(id);
            if (course is null)
                return ApiResponse<CourseResponse>.Fail("Course not found.", 404);

            // Apply only provided fields
            if (request.Title is not null) course.Title = request.Title;
            if (request.Description is not null) course.Description = request.Description;
            if (request.CategoryId.HasValue) course.CategoryId = request.CategoryId.Value;
            if (request.Price.HasValue) course.Price = request.Price.Value;
            if (request.DurationMinutes.HasValue) course.DurationMinutes = request.DurationMinutes.Value;
            if (request.Status.HasValue) course.Status = request.Status.Value;
            course.UpdatedAt = DateTime.UtcNow;

            // Replace thumbnail if provided
            if (thumbnail is not null)
            {
                var (success, url, error) = await _cloudinary.UploadImageAsync(thumbnail, "xpresslearn/thumbnails");
                if (!success)
                    return ApiResponse<CourseResponse>.Fail($"Thumbnail upload failed: {error}");

                course.ThumbnailUrl = url;
            }

            // Replace resource file if provided
            if (resourceFile is not null)
            {
                var (success, url, error) = await _cloudinary.UploadFileAsync(resourceFile, "xpresslearn/resources");
                if (!success)
                    return ApiResponse<CourseResponse>.Fail($"Resource file upload failed: {error}");

                course.ResourceFileUrl = url;
            }

            await _courseRepo.UpdateAsync(course);

            // Re-fetch with JOINs
            var updated = await _courseRepo.GetByIdAsync(id);
            return ApiResponse<CourseResponse>.Ok(_mapper.Map<CourseResponse>(updated!));
        }

        // ── DELETE ──────────────────────────────────────────────────
        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            if (!await _courseRepo.ExistsAsync(id))
                return ApiResponse<bool>.Fail("Course not found.", 404);

            await _courseRepo.DeleteAsync(id);
            return ApiResponse<bool>.Ok(true, "Course deleted successfully.");
        }

        // ── GET CATEGORIES ──────────────────────────────────────────
        public async Task<ApiResponse<IEnumerable<CategoryResponse>>> GetCategoriesAsync()
        {
            var categories = await _courseRepo.GetCategoriesAsync();
            return ApiResponse<IEnumerable<CategoryResponse>>.Ok(
                _mapper.Map<IEnumerable<CategoryResponse>>(categories));
        }
    }
}