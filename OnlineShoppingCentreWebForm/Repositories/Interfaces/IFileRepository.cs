using OnlineShoppingCentreWebForm.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace OnlineShoppingCentreWebForm.Repositories.Interfaces
{
    public interface IFileRepository
    {
        Task<List<FileEntity>> UploadFilesAsync(IEnumerable<HttpPostedFile> files, string ownerType, int ownerId);
        Task DeleteFilesByOwnerAsync(string ownerType, int ownerId, bool deleteDirectory = false);
        Task ReplaceFilesAsync(IEnumerable<HttpPostedFile> files, string ownerType, int ownerId);
        Task<List<FileEntity>> GetFilesByOwnerAsync(string ownerType, int ownerId);
    }
}