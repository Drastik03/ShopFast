using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;
using ShopFast.Application.Contracts.Cloud;
using ShopFast.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Infrastructure.Services.Cloud
{
    public class CloudService : ICloud
    {
        private readonly Cloudinary _cloudinary;
        public CloudService(IOptions<CloudinarySettings> settings)
        {
            var config = settings.Value;

            if (string.IsNullOrEmpty(config.CloudName))
                throw new ArgumentException("CloudName no está configurado.");

            var account = new Account(config.CloudName, config.ApiKeyCloud, config.SecretKeyCloud);
            _cloudinary = new Cloudinary(account);
            _cloudinary.Api.Secure = true;
        }

        public async Task<string> AddFileAsync(string container, FileUploadDTO file)
        {
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, file.Content),
                Folder = container
            };

            var result = await _cloudinary.UploadAsync(uploadParams);

            if (result.StatusCode != System.Net.HttpStatusCode.OK)
                throw new Exception("Error uploading file to cloud: " + result.Error?.Message);

            return result.SecureUrl.ToString();
        }

        public Task<bool> DeleteFileAsync(string? route, string container)
        {
            throw new NotImplementedException();
        }
    }
}
