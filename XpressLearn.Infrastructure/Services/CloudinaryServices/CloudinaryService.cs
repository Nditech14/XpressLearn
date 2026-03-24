using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using XpressLearn.Core.Interfaces;

namespace XpressLearn.Infrastructure.Services.CloudinaryServices
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryService(IOptions<CloudinarySettings> options)
        {
            var s = options.Value;
            var account = new Account(s.CloudName, s.ApiKey, s.ApiSecret);
            _cloudinary = new Cloudinary(account) { Api = { Secure = true } };
        }

        /// <summary>
        /// Uploads an image to Cloudinary.
        /// Auto-transforms to 800x450 and optimises quality/format.
        /// Returns (Success, Url, ErrorMessage).
        /// </summary>
        public async Task<(bool Success, string? Url, string? Error)> UploadImageAsync(
            IFormFile file, string folder)
        {
            if (file.Length == 0)
                return (false, null, "File is empty.");

            // Only allow image types
            var allowed = new[] { "image/jpeg", "image/png", "image/webp", "image/gif" };
            if (!allowed.Contains(file.ContentType.ToLower()))
                return (false, null, $"Invalid image type: {file.ContentType}. Allowed: jpg, png, webp, gif.");

            try
            {
                await using var stream = file.OpenReadStream();

                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(file.FileName, stream),
                    Folder = folder,
                    UniqueFilename = true,
                    Overwrite = false,
                    // Auto-resize to 800x450 thumbnail, auto quality and format
                    Transformation = new Transformation()
                        .Width(800).Height(450)
                        .Crop("fill")
                        .Quality("auto")
                        .FetchFormat("auto")
                };

                var result = await _cloudinary.UploadAsync(uploadParams);

                if (result.Error is not null)
                    return (false, null, result.Error.Message);

                return (true, result.SecureUrl.ToString(), null);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }

        /// <summary>
        /// Uploads a raw resource file (PDF, ZIP, MP4, etc.) to Cloudinary.
        /// Returns (Success, Url, ErrorMessage).
        /// </summary>
        public async Task<(bool Success, string? Url, string? Error)> UploadFileAsync(
            IFormFile file, string folder)
        {
            if (file.Length == 0)
                return (false, null, "File is empty.");

            // Max 50 MB
            if (file.Length > 52_428_800)
                return (false, null, "File exceeds 50 MB limit.");

            try
            {
                await using var stream = file.OpenReadStream();

                var uploadParams = new RawUploadParams
                {
                    File = new FileDescription(file.FileName, stream),
                    Folder = folder,
                    UniqueFilename = true,
                    Overwrite = false
                };

                var result = await _cloudinary.UploadAsync(uploadParams);

                if (result.Error is not null)
                    return (false, null, result.Error.Message);

                return (true, result.SecureUrl.ToString(), null);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }
    }
}
