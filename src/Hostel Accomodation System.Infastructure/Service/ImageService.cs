using Hostel_Accomodation_System.Domain.Repository;
using Microsoft.AspNetCore.Http;

namespace Hostel_Accomodation_Sytem.Application.Service;

public class ImageService:IImageService
{
    public async Task<string> UploadImage(IFormFile file)
    {
        var folderPath=Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
        if(!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        var fileName = Guid.NewGuid().ToString() + file.FileName;
        var filePath = Path.Combine(folderPath,fileName);
       await using var stream = new FileStream(filePath,FileMode.Create);
        await file.CopyToAsync(stream);
        return fileName;
    }
}