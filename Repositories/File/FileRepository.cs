
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
namespace Global;
public class FileRepository(IWebHostEnvironment webHostEnvironment) : IFileRepository{
    public async Task<string> Save(IFormFile file)
    {
            var fileName = $"{Path.GetRandomFileName()}.{file.FileName.Split('.')[1]}";
            var path = $"/Files/{fileName}";
            using (var fileStream = new FileStream($"{webHostEnvironment.WebRootPath}{path}", FileMode.Create))
            {{
                await file.CopyToAsync(fileStream);
            }}
            return fileName;
    }
}
        