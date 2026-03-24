using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XpressLearn.Domain.Entities
{
    public class Attempt : BaseEntity
    {
        public int UserId { get; set; }
        public string? UserName { get; set; } 
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }   
        public string? CategoryName { get; set; }   
        public decimal Score { get; set; }
        public int ProgressPercent { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public DateTime LastAccessedAt { get; set; } = DateTime.UtcNow;
    }
}
