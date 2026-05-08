using AutoMapper;
using Hostel_Accomodation_Sytem.Application.Employee.Command.CreateEmployee;

namespace Hostel_Accomodation_Sytem.Application.Employee.Mapper;

public class EmployeeMapper:Profile
{
    public EmployeeMapper()
    {
        CreateMap<CreateEmployeeCommand, Hostel_Accomodation_System.Domain.Entities.Employee>();
        CreateMap<Hostel_Accomodation_System.Domain.Entities.Employee, ReadEmployeeDTO>().ForMember(o=>o.HostelName,
            opt=>opt.MapFrom(o=>o.Hostel.Name)).ReverseMap();
    }    
}