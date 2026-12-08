using GymManagment.Services.Interfaces;
using System.Net.Mime;

namespace GymManagment.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        //Max allowed size --> 5MB [5*1024*1024]
        private const long MaxFileSize = 5 * 1024 * 1024;

        //Allowed extensions
        private static readonly string[] AllowedExtensions = [".jpg", ".png", ".jpeg"];

        private readonly ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _env;
        public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return false;

            try
            {
                //folderName --> MembersPicture , fileName --> dfhjskjfvnkn.png
                var folderPath = Path.Combine(_env.ContentRootPath, folderName);
                var fullPath = Path.Combine(folderPath, Path.GetFileName(fileName));

                if (!File.Exists(fullPath)) return false;

                File.Delete(fullPath);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to delete the file : {fileName}");
                return false;
            }
        }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return null;

            //folderName --> MembersPicture , fileName --> dfhjskjfvnkn.png
            var folderPath = Path.Combine(_env.ContentRootPath, folderName);
            var fullPath = Path.Combine(folderPath, Path.GetFileName(fileName));

            if (!File.Exists(fullPath)) return null;

            var extension = Path.GetExtension(fullPath).ToLowerInvariant();

            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream" //Unknown binary file
            };

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, contentType);
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            //2] Validate uploaded file [exits , readable , not empty , not greater than 5MB]
            if (fileStream is null || !fileStream.CanRead) return null!;
            if (fileStream.Length == 0) return null!;

            if (fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning($"Reject upload --> file too large : {fileStream.Length} bytes");
                return null!;
            }

            //2] Validate extension
            var extension = Path.GetExtension(fileName).ToLowerInvariant(); //MAN.PNG --> .png

            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning($"Reject upload --> file extension not allowed : {extension}");
                return null!;
            }

            //3] Prepare the upload folder
            // get the folder path and create it if it doesn't exist
            //D:\Back_End\Route Course\08 MVC\Session 02\Assignment\GymManagmentSolution\GymManagment\MembersPictures\

            var uploadsFolder = Path.Combine(_env.ContentRootPath, folderName);
            Directory.CreateDirectory(uploadsFolder);

            //4] Generate unique file name
            var storedFileName = $"{Guid.NewGuid()}{extension}";

            //Generate full path [FolderPath + FileName]
            var filePath = Path.Combine(uploadsFolder, storedFileName);


            try
            {
                //5] Save the uploaded file on the server

                await using var fs = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs, ct);

                //6] Return the generated file name to store in the database
                return storedFileName;

            }
            catch (Exception)
            {
                _logger.LogError($"Failed to upload the file {fileName}");
                return null!;
            }

        }
    }
}
