
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.Threading.Tasks;

namespace YourProject.Controllers
{
    [ApiController]
 
    public class UploadController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;

        public UploadController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpGet("api/v1/get-images")]
        public IActionResult GetImages()
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                return Ok(new List<string>()); // إرجاع قائمة فارغة إذا لم يكن المجلد موجوداً
            }

            var files = Directory.GetFiles(uploadsFolder)
                                 .Select(file => $"{Request.Scheme}://{Request.Host}/uploads/{Path.GetFileName(file)}")
                                 .ToList();

            return Ok(files); // إرجاع قائمة الروابط
        }


        [HttpPost("api/v1/upload-image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            // التحقق من نوع الملف (صور فقط)
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest("Invalid file type. Only images are allowed.");
            }

            // إنشاء اسم ملف فريد لتجنب التداخل
            var fileName = $"{Guid.NewGuid()}{extension}";
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");

            // التأكد من وجود المجلد
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var filePath = Path.Combine(uploadsFolder, fileName);

            // حفظ الملف
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // إرجاع رابط الملف (يمكن الوصول إليه عبر الويب)
            var fileUrl = $"{Request.Scheme}://{Request.Host}/uploads/{fileName}";
            return Ok(new { Message = "Image uploaded successfully.", FileUrl = fileUrl });
        }
    }
}