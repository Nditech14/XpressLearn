using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XpressLearn.Core.Interfaces
{
    public interface ICloudinaryService
    {
        Task<(bool Success, string? Url, string? Error)> UploadImageAsync(IFormFile file, string folder);
        Task<(bool Success, string? Url, string? Error)> UploadFileAsync(IFormFile file, string folder);
    }
}
