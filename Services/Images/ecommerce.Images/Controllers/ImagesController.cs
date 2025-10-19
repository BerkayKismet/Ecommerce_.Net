using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ecommerce.Images.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ImagesController> _logger;

        public ImagesController(IWebHostEnvironment environment, ILogger<ImagesController> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        /// <summary>
        /// Görsel yükleme endpoint'i
        /// </summary>
        [HttpPost("upload")]
        [Authorize(Policy = "ImageFullPermission")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new { message = "Dosya bulunamadı veya boş." });
                }

                // Dosya uzantısı kontrolü
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    return BadRequest(new { message = "Geçersiz dosya formatı. Sadece jpg, jpeg, png, gif, webp dosyaları yüklenebilir." });
                }

                // Dosya boyutu kontrolü (5MB)
                if (file.Length > 5 * 1024 * 1024)
                {
                    return BadRequest(new { message = "Dosya boyutu 5MB'dan büyük olamaz." });
                }

                // Benzersiz dosya adı oluştur
                var fileName = $"{Guid.NewGuid()}{extension}";
                var uploadsFolder = Path.Combine(_environment.ContentRootPath, "uploads");

                // Uploads klasörü yoksa oluştur
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, fileName);

                // Dosyayı kaydet
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                _logger.LogInformation($"Görsel başarıyla yüklendi: {fileName}");

                return Ok(new
                {
                    success = true,
                    message = "Görsel başarıyla yüklendi.",
                    fileName = fileName,
                    fileUrl = $"/api/Images/{fileName}"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Görsel yükleme sırasında hata oluştu.");
                return StatusCode(500, new { message = "Görsel yükleme sırasında bir hata oluştu.", error = ex.Message });
            }
        }

        /// <summary>
        /// Görsel indirme/görüntüleme endpoint'i
        /// </summary>
        [HttpGet("{fileName}")]
        [AllowAnonymous]
        public IActionResult GetImage(string fileName)
        {
            try
            {
                var uploadsFolder = Path.Combine(_environment.ContentRootPath, "uploads");
                var filePath = Path.Combine(uploadsFolder, fileName);

                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound(new { message = "Görsel bulunamadı." });
                }

                var extension = Path.GetExtension(fileName).ToLowerInvariant();
                var contentType = extension switch
                {
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".png" => "image/png",
                    ".gif" => "image/gif",
                    ".webp" => "image/webp",
                    _ => "application/octet-stream"
                };

                var imageBytes = System.IO.File.ReadAllBytes(filePath);
                return File(imageBytes, contentType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Görsel okuma sırasında hata oluştu: {fileName}");
                return StatusCode(500, new { message = "Görsel okuma sırasında bir hata oluştu.", error = ex.Message });
            }
        }

        /// <summary>
        /// Görsel silme endpoint'i
        /// </summary>
        [HttpDelete("{fileName}")]
        [Authorize(Policy = "ImageFullPermission")]
        public IActionResult DeleteImage(string fileName)
        {
            try
            {
                var uploadsFolder = Path.Combine(_environment.ContentRootPath, "uploads");
                var filePath = Path.Combine(uploadsFolder, fileName);

                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound(new { message = "Görsel bulunamadı." });
                }

                System.IO.File.Delete(filePath);
                _logger.LogInformation($"Görsel başarıyla silindi: {fileName}");

                return Ok(new { success = true, message = "Görsel başarıyla silindi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Görsel silme sırasında hata oluştu: {fileName}");
                return StatusCode(500, new { message = "Görsel silme sırasında bir hata oluştu.", error = ex.Message });
            }
        }

        /// <summary>
        /// Tüm görselleri listeleme endpoint'i
        /// </summary>
        [HttpGet("list")]
        [Authorize(Policy = "ImageFullPermission")]
        public IActionResult ListImages()
        {
            try
            {
                var uploadsFolder = Path.Combine(_environment.ContentRootPath, "uploads");

                if (!Directory.Exists(uploadsFolder))
                {
                    return Ok(new { images = new List<object>() });
                }

                var files = Directory.GetFiles(uploadsFolder)
                    .Select(f => new
                    {
                        fileName = Path.GetFileName(f),
                        fileSize = new FileInfo(f).Length,
                        createdDate = System.IO.File.GetCreationTime(f),
                        fileUrl = $"/api/Images/{Path.GetFileName(f)}"
                    })
                    .OrderByDescending(f => f.createdDate)
                    .ToList();

                return Ok(new { images = files, count = files.Count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Görsel listeleme sırasında hata oluştu.");
                return StatusCode(500, new { message = "Görsel listeleme sırasında bir hata oluştu.", error = ex.Message });
            }
        }
    }
}

