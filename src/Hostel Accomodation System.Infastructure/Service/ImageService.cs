using Hostel_Accomodation_System.Domain.Repository;
using Microsoft.AspNetCore.Http;

namespace Hostel_Accomodation_Sytem.Application.Service;

public class ImageService:IImageService
{
    public async Task<string> UploadImage(Stream file,string fileName)
    {
        var folderPath=Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
        if(!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }
        var filePath = Path.Combine(folderPath,fileName);
       await using var stream = new FileStream(filePath,FileMode.Create);
        await file.CopyToAsync(stream);
        return fileName;
    }
}