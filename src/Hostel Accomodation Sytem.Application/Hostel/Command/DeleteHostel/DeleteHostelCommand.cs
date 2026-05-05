using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Command.DeleteHostel;

public class DeleteHostelCommand(string id):IRequest<bool>
{
    public string Id { get; set; } = id;
}