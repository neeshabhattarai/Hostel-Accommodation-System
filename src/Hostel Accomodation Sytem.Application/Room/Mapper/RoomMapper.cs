using AutoMapper;
using Hostel_Accomodation_Sytem.Application.Room.Command.CreateRoom;
using Hostel_Accomodation_Sytem.Application.Room.Command.UpdateRoom;

namespace Hostel_Accomodation_Sytem.Application.Room.Mapper;

public class RoomMapper:Profile
{
  public RoomMapper()
  {
    CreateMap<Hostel_Accomodation_System.Domain.Entities.Room, ReadRoomDTO>()
      .ForMember(o=>o.HostelId,opt=>opt.MapFrom(hostel=>hostel.HostelId)).ForMember(o=>o.HostelName,opt=>opt.MapFrom(t=>t.Hostel.Name));
    CreateMap<CreateRoomCommand, Hostel_Accomodation_System.Domain.Entities.Room>().ForMember(x=>x.Room_Image,opt=>opt.Ignore());
    CreateMap<UpdateRoomCommand, Hostel_Accomodation_System.Domain.Entities.Room>();
    
  }  
}