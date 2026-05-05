using Hostel_Accomodation_Sytem.Application.Hostel.Command.CreateHostel;
using Hostel_Accomodation_Sytem.Application.Hostel.Command.DeleteHostel;
using Hostel_Accomodation_Sytem.Application.Hostel.Command.UpdateHostel;
using Hostel_Accomodation_Sytem.Application.Hostel.Queries.GetAllHostel;
using Hostel_Accomodation_Sytem.Application.Hostel.Queries.GetHostelById;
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

    [HttpPost]
    public async Task<IActionResult> UpdateHostel(UpdateHostelCommand command)
    {
        var result=await _mediator.Send(command);
        return Ok(result);
    }
    [HttpGet]
    public async Task<IActionResult> GetHostels(GetAllHostelCommand command)
    {
        var result =await _mediator.Send(command);
        return Ok(result);
    }
    
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetHostelById(string Id )
    {
        var result =await _mediator.Send(new GetHostelByIdCommand(Id));
        if(result==null)
            return NotFound();
        return Ok(result);
    }
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> DeleteHostel(string Id )
    {
        var result =await _mediator.Send(new DeleteHostelCommand(Id));
        if(result==false)
            return NotFound();
        return NoContent();
    }
    
}