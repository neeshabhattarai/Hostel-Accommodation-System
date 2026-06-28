using AutoMapper;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Room.Command.CreateRoom;

public class CreateRoomHandler(IUnitofWork unitofWork,IMapper mapper,IImageService imageService):IRequestHandler<CreateRoomCommand,ReadRoomDTO>
{
    public async Task<ReadRoomDTO> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
    {
        var status=request.Room_Status=="closed"?Status.Closed:request.Room_Status=="open"?Status.Open:Status.Closed;
       var mapping= mapper.Map<Hostel_Accomodation_System.Domain.Entities.Room>(request);
       foreach (var image in request.Room_ImageFile)
       {
           var filePath= await imageService.UploadImage(image.OpenReadStream(),Guid.NewGuid().ToString()+image.FileName);
           mapping.Room_Image.Add(filePath);
 
       }
       mapping.Room_Status = status;
       var result = default(Hostel_Accomodation_System.Domain.Entities.Room);
       try
       {
           await unitofWork.BeginTransaction(cancellationToken); 
           result=await unitofWork.Room.AddRoom(mapping);
           await unitofWork.SaveChangesAsync(cancellationToken);
           await unitofWork.CommitTransaction(cancellationToken);

       }
       catch (Exception e)
       {
           await unitofWork.RollbackTransaction(cancellationToken);
       }
       
       return(mapper.Map<ReadRoomDTO>(result));
    }
}