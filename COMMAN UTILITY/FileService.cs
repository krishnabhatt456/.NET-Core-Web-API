using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace COMMAN_UTILITY
{
    public class FileService
    {

        private readonly IConfiguration _config;

        public FileService(IConfiguration config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }
        public async Task<string> SaveFileAsync(IFormFile file, string subFolder = "uploads", string subsubFolder = "", string staticFilePath = "")
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty or null.");

            try
            {
                var baseFolderPath = Path.Combine(Directory.GetCurrentDirectory(), staticFilePath);
                var folderPath = Path.Combine(baseFolderPath, subFolder, subsubFolder);

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                //  Include subsubFolder in relative path
                var relativePath = string.IsNullOrEmpty(subsubFolder)
                    ? Path.Combine(subFolder, fileName)
                    : Path.Combine(subFolder, subsubFolder, fileName);

                return "/" + relativePath.Replace("\\", "/");
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
