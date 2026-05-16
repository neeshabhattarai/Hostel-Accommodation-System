using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Command.DeleteHostel;

public class DeleteHostelHandler(IUnitofWork unitofWork):IRequestHandler<DeleteHostelCommand,bool>
{
    public async Task<bool> Handle(DeleteHostelCommand request, CancellationToken cancellationToken)
    {
        var hostelData=await unitofWork.Hostel.GetHostelById(request.Id);
        if (hostelData == null)
        {
            return false;
        }
        unitofWork.Hostel.DeleteHostel(hostelData);
        await unitofWork.SaveChangesAsync(CancellationToken.None);
        return true;
    }
}