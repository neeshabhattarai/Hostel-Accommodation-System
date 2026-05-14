using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Customer.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Customer.Queries.GetCustomerById;

public class GetCustomerByIdHandler(ICustomer customerRepo,IMapper mapper):IRequestHandler<GetCustomerByIdCommand,ReadCustomerDTO?>
{
    public async Task<ReadCustomerDTO?> Handle(GetCustomerByIdCommand request, CancellationToken cancellationToken)
    {
       var customer=await customerRepo.GetCustomerById(request.Id);
       if (customer == null)
       {
           return null;
       }
       return mapper.Map<ReadCustomerDTO>(customer);
    }
}