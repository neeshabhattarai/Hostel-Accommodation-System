using Hostel_Accomodation_System.Domain.Repository;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Command.DeleteHostel;

public class DeleteHostelHandler(IHostel hostel):IRequestHandler<DeleteHostelCommand,bool>
{
    public async Task<bool> Handle(DeleteHostelCommand request, CancellationToken cancellationToken)
    {
        var hostelData=await hostel.GetHostelById(request.Id);
        if (hostelData == null)
        {
            return false;
        }

        await hostel.DeleteHostel(hostelData);
        return true;
    }
}