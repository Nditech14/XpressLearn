using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XpressLearn.Core.DTOs.UserDtos.Response
{
    public class AttemptResponse
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }
        public string? CategoryName { get; set; }
        public decimal Score { get; set; }
        public int ProgressPercent { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime LastAccessedAt { get; set; }
    }

}
