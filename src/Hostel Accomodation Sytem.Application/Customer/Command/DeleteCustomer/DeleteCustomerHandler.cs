using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Customer.Command.DeleteCustomer;

public class DeleteCustomerHandler(ICustomer customerRepo):IRequestHandler<DeleteCustomerByIdCommand,bool>
{
    public async Task<bool> Handle(DeleteCustomerByIdCommand request, CancellationToken cancellationToken)
    {
        var result =await customerRepo.GetCustomerById(request.customerId);
        if (result==null)
        {
            return false;
        }

        await customerRepo.DeleteCustomer(result);
        return true;
        
    }
}