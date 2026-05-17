using Microsoft.AspNetCore.Http;

namespace Hostel_Accomodation_System.Domain.Repository;

public interface IImageService
{
 Task<string> UploadImage(IFormFile file);
}