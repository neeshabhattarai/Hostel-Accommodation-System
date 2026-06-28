using AutoMapper;
using Hostel_Accomodation_Sytem.Application.Hostel.Command.CreateHostel;
using Hostel_Accomodation_Sytem.Application.Hostel.Command.UpdateHostel;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Mapper;

public class HostelMapper:Profile
{
    public HostelMapper()
    {
        CreateMap<Hostel_Accomodation_System.Domain.Entities.Hostel,ReadHostelDTO>().ReverseMap();
        CreateMap<CreateHostelCommand,Hostel_Accomodation_System.Domain.Entities.Hostel>().ReverseMap();
        CreateMap<UpdateHostelCommand,Hostel_Accomodation_System.Domain.Entities.Hostel>().ReverseMap();
        
    }
    
}