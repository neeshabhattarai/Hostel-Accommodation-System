using System.Security.Claims;
using Hostel_Accomodation_System.Application.Booking.Queries.GetAllRecommendation;
using Hostel_Accomodation_Sytem.Application.Room.Command.CreateRoom;
using Hostel_Accomodation_Sytem.Application.Room.Command.DeleteRoom;
using Hostel_Accomodation_Sytem.Application.Room.Command.UpdateRoom;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using Hostel_Accomodation_Sytem.Application.Room.Queries.GetAllRoom;
using Hostel_Accomodation_Sytem.Application.Room.Queries.GetAllRooms;
using Hostel_Accomodation_Sytem.Application.Room.Queries.GetRoomById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hostel_Accomodation_System.Controller;
[ApiController]
[Route("api/[controller]/[action]")]

public class RoomController(IMediator mediator,IGetAllRecommendationHandler handler):ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReadRoomDTO>>> GetAllRooms([FromQuery]GetAllRoomCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }
    
    [HttpGet("allRoom")]
    public async Task<IActionResult> GetAllRooms()
    {
       var result=await mediator.Send(new GetAllRoomsCommand());
       return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadRoomDTO>> GetRoomById([FromRoute]int id)
    {
        var result = await mediator.Send(new GetRoomByIdCommand(id));
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }
    [Authorize]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ReadRoomDTO>> CreateRoom([FromForm]CreateRoomCommand command)
    {
      
        var result = await mediator.Send(command);
        return CreatedAtAction(null,new { id = result.Room_Id }, result);
    }
    [Authorize]
    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateRoom([FromRoute]int id,[FromBody] UpdateRoomCommand command)
    {
        command.Room_Id = id;
        var result = await mediator.Send(command);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
        
    }
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoom([FromRoute] int id)
    {
        var result = await mediator.Send(new DeleteRoomCommand(id));
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
    }
    [HttpPost]
    public async Task<IActionResult> FindBestRoom(
        GetAllRecommendationCommand request)
    {
        var result= await handler.Handle(request) ;
        return Ok(result);
    }
    
}