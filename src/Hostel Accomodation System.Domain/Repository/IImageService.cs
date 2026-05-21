

namespace Hostel_Accomodation_System.Domain.Repository;

public interface IImageService
{
 Task<string> UploadImage(Stream file,string fileName);
}