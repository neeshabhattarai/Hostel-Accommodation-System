using Hostel_Accomodation_Sytem.Application.Hostel.Command.CreateHostel;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hostel_Accomodation_System.Controller;
[ApiController]
[Route("[controller]/[action]")]
[Authorize]
public class HostelController:ControllerBase
{
    private readonly IMediator _mediator;

    public HostelController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPost]
    public async Task<IActionResult> CreateHostel(CreateHostelCommand command)
    {
       var result=await _mediator.Send(command);
       return CreatedAtAction(null,new { id = result.HostelId }, result);
       
    }
}