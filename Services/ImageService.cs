using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace NitroLiquor.API.Services
{
    public class ImageService : IImageService
    {
        private readonly Cloudinary _cloudinary;

        public ImageService(IConfiguration configuration)
        {
            // Leemos tus credenciales desde el appsettings.json
            var account = new Account(
                configuration["Cloudinary:CloudName"],
                configuration["Cloudinary:ApiKey"],
                configuration["Cloudinary:ApiSecret"]
            );

            _cloudinary = new Cloudinary(account);
        }

        public async Task<string> UploadImageAsync(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0)
                return string.Empty;

            using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = folderName, // Carpeta donde se guardará (ej. "Productos")
                // Transformación opcional para evitar que suban imágenes de 10MB y saturen la app
                Transformation = new Transformation().Height(800).Width(800).Crop("limit")
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);

            if (uploadResult.Error != null)
                throw new Exception(uploadResult.Error.Message);

            // Retornamos la URL pública (https) que nos da Cloudinary
            return uploadResult.SecureUrl.ToString();
        }
    }
}