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
        request.Room_Status = null;
       var mapping= mapper.Map<Hostel_Accomodation_System.Domain.Entities.Room>(request);
     var filePath= await imageService.UploadImage(request.Room_ImageFile.OpenReadStream(),Guid.NewGuid().ToString()+request.Room_ImageFile.FileName);
     mapping.Room_Image = filePath;
       mapping.Room_Status = status;
       var result=await unitofWork.Room.AddRoom(mapping);
       await unitofWork.SaveChangesAsync(CancellationToken.None);
       return(mapper.Map<ReadRoomDTO>(result));
    }
}