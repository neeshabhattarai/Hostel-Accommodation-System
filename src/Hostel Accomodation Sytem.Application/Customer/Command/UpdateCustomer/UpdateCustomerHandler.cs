using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Customer.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Customer.Command.UpdateCustomer;

public class UpdateCustomerHandler(ICustomer customerRepo,IMapper mapper):IRequestHandler<UpdateCustomerCommand,ReadCustomerDTO?>
{
    public async Task<ReadCustomerDTO?> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var result=await customerRepo.UpdateCustomer(mapper.Map<Hostel_Accomodation_System.Domain.Entities.Customer>(request));
        if (result == null)
        {
            return null;
        }
        return mapper.Map<ReadCustomerDTO>(result);
    }
}