using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XpressLearn.Domain.Enums;

namespace XpressLearn.Core.DTOs.UserDtos.Requests
{
    public class UpdateCourseRequest
    {
        [MaxLength(255)] public string? Title { get; set; }
        [MaxLength(2000)] public string? Description { get; set; }
        public int? CategoryId { get; set; }
        public decimal? Price { get; set; }
        public int? DurationMinutes { get; set; }
        public CourseStatus? Status { get; set; }
    }
}
