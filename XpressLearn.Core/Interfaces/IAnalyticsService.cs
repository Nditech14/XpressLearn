using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XpressLearn.Core.DTOs.AnalyticsDtos;
using XpressLearn.Core.Response;

namespace XpressLearn.Core.Interfaces
{
    public interface IAnalyticsService
    {
        Task<ApiResponse<IEnumerable<LeaderboardResponse>>> GetLeaderboardAsync();
        Task<ApiResponse<OverallStatsResponse>> GetStatsAsync();
    }

}
