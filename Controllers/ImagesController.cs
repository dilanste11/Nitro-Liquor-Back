using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NitroLiquor.API.Services;

namespace NitroLiquor.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")] // Exigimos el token para probar seguridad completa
    public class ImagesController : ControllerBase
    {
        private readonly IImageService _imageService;

        public ImagesController(IImageService imageService)
        {
            _imageService = imageService;
        }

        [HttpPost("upload-test")]
        public async Task<IActionResult> UploadTest(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Debes adjuntar un archivo.");

            // Enviamos la imagen a una carpeta llamada "NitroTest" en Cloudinary
            var imageUrl = await _imageService.UploadImageAsync(file, "NitroTest");

            return Ok(new
            {
                Message = "¡Imagen subida con éxito!",
                Url = imageUrl
            });
        }
    }
}