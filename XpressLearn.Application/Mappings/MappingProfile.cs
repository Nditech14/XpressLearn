using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XpressLearn.Core.DTOs.AnalyticsDtos;
using XpressLearn.Core.DTOs.UserDtos.Requests;
using XpressLearn.Core.DTOs.UserDtos.Response;
using XpressLearn.Core.Interfaces;
using XpressLearn.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace XpressLearn.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ── User ────────────────────────────────────────
            CreateMap<User, UserResponse>().ReverseMap();

            CreateMap<CreateUserRequest, User>()
                .ForMember(d => d.PasswordHash, o => o.Ignore())   // set manually in service
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Id, o => o.Ignore());

            // ── Category ────────────────────────────────────
            CreateMap<Category, CategoryResponse>();

            // ── Course ──────────────────────────────────────
            CreateMap<Course, CourseResponse>().ReverseMap();

            CreateMap<CreateCourseRequest, Course>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore());

            // ── Attempt ─────────────────────────────────────
            CreateMap<Attempt, AttemptResponse>();

            // ── Analytics ───────────────────────────────────
            CreateMap<LeaderboardEntry, LeaderboardResponse>();
            CreateMap<StatsEntry, OverallStatsResponse>();
        }
    }
}
