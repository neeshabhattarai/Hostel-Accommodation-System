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
[Route("api/[controller]/[action]")]

public class HostelController:ControllerBase
{
    private readonly IMediator _mediator;

    public HostelController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPost]
    [Authorize(Policy =  "IsAdmin")]
    public async Task<IActionResult> CreateHostel(CreateHostelCommand command)
    {
       var result=await _mediator.Send(command);
       return CreatedAtAction(null,new { id = result.HostelId }, result);
    }
    [HttpPut]
    [Route("{id}")]
    [Authorize(Policy =  "IsAdmin")]
    public async Task<IActionResult> UpdateHostel([FromBody]UpdateHostelCommand command,[FromRoute]string id)
    {
        command.HostelId = id;
        var result=await _mediator.Send(command);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }
    [HttpGet]
    public async Task<IActionResult> GetHostels([FromQuery]GetAllHostelCommand command)
    {
        var result =await _mediator.Send(command);
        return Ok(result);
    }
    
    [HttpGet]
    [Route("{id}")]
    [Authorize(Policy =  "IsAdmin")]
    public async Task<IActionResult> GetHostelById([FromRoute] string id )
    {
        var result =await _mediator.Send(new GetHostelByIdCommand(id));
        if(result==null)
            return NotFound();
        return Ok(result);
    }
    [HttpDelete]
    [Route("{id}")]
    [Authorize(Policy =  "IsAdmin")]
    public async Task<IActionResult> DeleteHostel([FromRoute] string id )
    {
        var result =await _mediator.Send(new DeleteHostelCommand(id));
        if(result==false)
            return NotFound();
        return NoContent();
    }
    
}