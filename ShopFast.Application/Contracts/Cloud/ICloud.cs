using ShopFast.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.Contracts.Cloud
{
    public interface ICloud
    {
        Task<string> AddFileAsync(string container, FileUploadDTO file);
        Task<bool> DeleteFileAsync(string? route, string container);
        async Task<string> UpdateFileAsync(string container, string formFile, string? route)
        {
            await DeleteFileAsync(route, container);
            return await AddFileAsync(container, new FileUploadDTO { FileName = formFile, Content = File.OpenRead(formFile) });
        }
    }
}