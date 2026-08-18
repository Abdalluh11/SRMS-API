using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Api.HelperController
{
    public class ImageClass : IImageClass
    {

        private readonly IWebHostEnvironment _environment;

        public ImageClass(
            IWebHostEnvironment environment)
        {
            _environment = environment;
        }
        public  async Task<string> SaveImageAsync(IFormFile image, string pathImage)
        {
            
            // Create Folder
            var folderPath = Path.Combine(_environment.WebRootPath ?? "wwwroot", "images", pathImage);
            Directory.CreateDirectory(folderPath);

          
            // change the Image Name 
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
            var fullPath = Path.Combine(folderPath, fileName);


            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            return $"/images/{pathImage}/{fileName}";
        }

    }




public interface IImageClass {
    Task<string> SaveImageAsync(IFormFile image, string pathImage);
}

}