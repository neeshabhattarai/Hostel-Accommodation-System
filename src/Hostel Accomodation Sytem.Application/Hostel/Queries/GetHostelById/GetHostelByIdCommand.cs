using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Queries.GetHostelById;

public class GetHostelByIdCommand(string id):IRequest<ReadHostelDTO>
{
    public string Id { get; set; } = id;
}