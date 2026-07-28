using System.Net;
using api2_sql_server.dto.request;
using Azure.Core;

namespace api2_sql_server.Helpers
{
    public class Image
    {
        public static async Task<string> Upload(ProductRequest dto, IWebHostEnvironment _env)
        {
            string ImageUrl = "";

            if (dto.Image != null)
            {

                string uploadsFolder =
                    Path.Combine(_env.WebRootPath, "images");

                Directory.CreateDirectory(uploadsFolder);

                string fileName = Guid.NewGuid() +
                                   Path.GetExtension(dto.Image.FileName);

                string filePath = Path.Combine(uploadsFolder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);

                await dto.Image.CopyToAsync(stream);

                ImageUrl = $"/images/{fileName}";
            }
            return ImageUrl;
        }
    }
}
