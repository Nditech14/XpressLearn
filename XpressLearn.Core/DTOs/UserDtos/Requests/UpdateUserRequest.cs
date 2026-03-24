using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XpressLearn.Core.DTOs.UserDtos.Requests
{
    public class UpdateUserRequest
    {
        [MaxLength(100)] public string? FirstName { get; set; }
        [MaxLength(100)] public string? LastName { get; set; }
        public string? Bio { get; set; }
        public bool? IsActive { get; set; }
    }
}
