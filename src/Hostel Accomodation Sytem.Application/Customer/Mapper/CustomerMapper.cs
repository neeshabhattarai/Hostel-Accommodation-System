using AutoMapper;
using Hostel_Accomodation_Sytem.Application.Customer.Command.CreateCustomer;
using Hostel_Accomodation_Sytem.Application.Customer.Command.UpdateCustomer;
using Hostel_Accomodation_Sytem.Application.Customer.DTO;

namespace Hostel_Accomodation_Sytem.Application.Customer.Mapper;

public class CustomerMapper:Profile
{
 public CustomerMapper()
 {
  CreateMap<CreateCustomerCommand, Hostel_Accomodation_System.Domain.Entities.Customer>();
  CreateMap<UpdateCustomerCommand, Hostel_Accomodation_System.Domain.Entities.Customer>();
  CreateMap<Hostel_Accomodation_System.Domain.Entities.Customer, ReadCustomerDTO>();
 }   
}