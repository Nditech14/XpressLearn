using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XpressLearn.Core.DTOs.UserDtos.Requests
{
    public class CreateAttemptRequest
    {
        [Required] public int UserId { get; set; }
        [Required] public int CourseId { get; set; }
    }

    public class UpdateAttemptRequest
    {
        [Range(0, 100)] public decimal? Score { get; set; }
        [Range(0, 100)] public int? ProgressPercent { get; set; }
        public bool? IsCompleted { get; set; }
    }
}
