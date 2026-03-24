using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XpressLearn.Domain.Enums;

namespace XpressLearn.Core.DTOs.UserDtos.Requests
{
    public class CreateCourseRequest
    {
        [Required, MaxLength(255)] public string Title { get; set; } = string.Empty;
        [MaxLength(2000)] public string? Description { get; set; }
        [Required] public int CategoryId { get; set; }
        [Required] public int InstructorId { get; set; }
        [Range(0, 99999)] public decimal Price { get; set; }
        [Range(1, 100000)] public int DurationMinutes { get; set; }
        public CourseStatus Status { get; set; } = CourseStatus.Draft;
    }

}
