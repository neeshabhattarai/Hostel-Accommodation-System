using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Customer.Command.CreateCustomer;

public class CreateCustomerHandler(ICustomer customerRepo,IMapper mapper):IRequestHandler<CreateCustomerCommand,string>
{
    public async Task<string> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var mapperResult = mapper.Map<Hostel_Accomodation_System.Domain.Entities.Customer>(request);
        var result = await customerRepo.AddCustomer(mapperResult);
        return result;
    }
}