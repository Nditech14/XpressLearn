using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XpressLearn.Core.DTOs.AnalyticsDtos;
using XpressLearn.Core.Interfaces;
using XpressLearn.Core.Response;

namespace XpressLearn.Application.Services
{

    public class AnalyticsService : IAnalyticsService
    {
        private readonly IAnalyticsRepository _repo;
        private readonly IMapper _mapper;

        public AnalyticsService(IAnalyticsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<ApiResponse<IEnumerable<LeaderboardResponse>>> GetLeaderboardAsync()
        {
            var entries = await _repo.GetLeaderboardAsync();
            return ApiResponse<IEnumerable<LeaderboardResponse>>.Ok(
                _mapper.Map<IEnumerable<LeaderboardResponse>>(entries));
        }

        public async Task<ApiResponse<OverallStatsResponse>> GetStatsAsync()
        {
            var stats = await _repo.GetStatsAsync();
            return ApiResponse<OverallStatsResponse>.Ok(_mapper.Map<OverallStatsResponse>(stats));
        }
    }

}
