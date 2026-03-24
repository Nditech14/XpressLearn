using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XpressLearn.Domain.Enums;

namespace XpressLearn.Core.DTOs.UserDtos.Requests
{
    public class CreateUserRequest
    {
        [Required, MaxLength(100)] public string FirstName { get; set; } = string.Empty;
        [Required, MaxLength(100)] public string LastName { get; set; } = string.Empty;
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required, MinLength(8)] public string Password { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Student;
        public string? Bio { get; set; }
    }
}
