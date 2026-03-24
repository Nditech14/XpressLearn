using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XpressLearn.Core.DTOs.AnalyticsDtos
{
    public class LeaderboardResponse
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public decimal HighestScore { get; set; }
        public DateTime AchievedAt { get; set; }
    }

    public class OverallStatsResponse
    {
        public int TotalUsers { get; set; }
        public int TotalCourses { get; set; }
        public int TotalAttempts { get; set; }
        public double OverallAverageScore { get; set; }
        public int TotalCompletions { get; set; }
    }

}
