using OnlineShoppingCentreWebForm.Data;
using OnlineShoppingCentreWebForm.Helpers;
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace OnlineShoppingCentreWebForm.Repositories
{
    public class FileRepository : IFileRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly string _rootPath;

        public FileRepository(ApplicationDbContext context)
        {
            _context = context;
            _rootPath = HttpContext.Current.Server.MapPath("~/");
        }

        public async Task<List<FileEntity>> UploadFilesAsync(
            IEnumerable<HttpPostedFile> files,
            string ownerType,
            int ownerId)
        {
            var uploaded = new List<FileEntity>();

            var ownerFolder = ownerType.ToLowerInvariant();

            var uploadDir = Path.Combine(
                _rootPath,
                "uploads",
                ownerFolder,
                ownerId.ToString());

            Directory.CreateDirectory(uploadDir);

            foreach (var file in files)
            {
                if (file == null || file.ContentLength == 0)
                    continue;

                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

                var newFileName = Guid.NewGuid().ToString() + ext;

                var filePath = Path.Combine(uploadDir, newFileName);

                using (var stream = new FileStream(
                    filePath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None))
                {
                    await file.InputStream.CopyToAsync(stream);
                }

                var entity = new FileEntity
                {
                    Type = FileValidator.GetFileType(file.FileName),
                    OwnerType = ownerType,
                    OwnerId = ownerId,
                    Path = "/uploads/" + ownerFolder + "/" +
                           ownerId + "/" + newFileName,
                    OriginalName = Path.GetFileName(file.FileName),
                    Size = file.ContentLength
                };

                _context.Files.Add(entity);

                uploaded.Add(entity);
            }

            return uploaded;
        }

        public async Task DeleteFilesByOwnerAsync(string ownerType, int ownerId)
        {
            var files = await _context.Files
                .Where(f => f.OwnerType == ownerType && f.OwnerId == ownerId)
                .ToListAsync();

                    foreach (var file in files)
                    {
                        var relativePath = file.Path
                            .TrimStart('/', '\\')
                            .Replace('/', Path.DirectorySeparatorChar);

                        var fullPath = Path.Combine(_rootPath, relativePath);

                        if (File.Exists(fullPath))
                        {
                            File.Delete(fullPath);
                        }
                    }

            _context.Files.RemoveRange(files);
        }

        public async Task ReplaceFilesAsync(IEnumerable<HttpPostedFile> files, string ownerType, int ownerId)
        {
            await DeleteFilesByOwnerAsync(ownerType, ownerId);
            await UploadFilesAsync(files, ownerType, ownerId);
        }

        public async Task<List<FileEntity>> GetFilesByOwnerAsync(string ownerType, int ownerId)
        {
            return await _context.Files
                .Where(f => f.OwnerType == ownerType && f.OwnerId == ownerId)
                .ToListAsync();
        }
    }
}