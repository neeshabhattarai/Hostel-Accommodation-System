using System.Security.Claims;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Infastructure.Persistency;
using Hostel_Accomodation_Sytem.Application.Booking.Command.CancelBooking;
using Hostel_Accomodation_Sytem.Application.Booking.Command.CreateBooking;
using Hostel_Accomodation_Sytem.Application.Booking.Command.DeleteBooking;
using Hostel_Accomodation_Sytem.Application.Booking.Command.UpdateBooking;
using Hostel_Accomodation_Sytem.Application.Booking.Queries.GetAllBooking;
using Hostel_Accomodation_Sytem.Application.Booking.Queries.GetAllBookings;
using Hostel_Accomodation_Sytem.Application.Booking.Queries.GetBookingByCustomerId;
using Hostel_Accomodation_Sytem.Application.Booking.Queries.GetBookingById;
using Hostel_Accomodation_Sytem.Application.Customer.Queries.GetCustomerById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hostel_Accomodation_System.Controller;
[ApiController]
[Route("api/[action]")]
[Authorize]
public class BookingController(IMediator mediator,UserManager<User> userManager,HostelDb _context):ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllBooking([FromQuery]GetAllBookingCommand command)
    {
       var result=await mediator.Send(command);
       foreach (var cus in result._data)
       { var customer=await userManager.FindByIdAsync(cus.CustomerId);
           cus.CustomerName = customer.UserName;
       }
       return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookingById([FromRoute] string id)
    {
      var result=await  mediator.Send(new GetBookingByIdCommand(id));
      if (result == null)
      {
          return NotFound();
      }
      return Ok(result);
    }
    [HttpGet]
    public async Task<IActionResult> GetCustomerBookingById()
    {
        var id=User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        var result=await  mediator.Send(new GetBookingByCustomerIdCommand(id));
        if (result == null)
        {
            return NotFound();
        }
        
        foreach (var r in result)
        {
            r.CustomerName = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        }
        return Ok(result);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooking([FromRoute] string id)
    {
        var result=await  mediator.Send(new DeleteBookingCommand(id));
        if (result==false)
        {
            return NotFound();
        }
        return NoContent();
    }
    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateBookingById([FromRoute] string id,[FromBody] UpdateBookingCommand command)
    {
        command.BookingId = id;
        var result=await  mediator.Send(command);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }
    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> CancelBooking([FromRoute] string id)
    {
       var result= await mediator.Send(new CancelBookingCommand(id));
       if (result == false)
       {
           return NotFound();
       }
       return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingCommand command)
    {
        var customerId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        if (customerId == null)
        {
            return BadRequest();
        }
        command.CustomerId = customerId;
        var checkIn = DateTime.Parse(command.CheckInDate).ToUniversalTime();
        var checkOut = DateTime.Parse(command.CheckOutDate).ToUniversalTime();
        
        var hasOverlap = await _context.Bookings.AnyAsync(b =>
            b.RoomId == 
            command.RoomId&&
            b.BookingStatus == BookingStatus.Confirmed &&
            checkIn < b.CheckOutDate &&
            checkOut > b.CheckInDate);
        if (hasOverlap)
        {
            return BadRequest(new {message="Booking Already exists at given date"});
        }

        var result = await mediator.Send(command);
        return CreatedAtAction(null,new{Id=result},result);
    }
    
    [HttpGet("allBooking")]
    public async Task<IActionResult> GetAllBookings()
    {
        var result = await mediator.Send(new GetAllBookingsCommand());
        foreach (var r in result)
        {
            var user = await userManager.FindByIdAsync(r.CustomerId);
            r.CustomerName = user.Email;
        }
        return Ok(result);
    }
    
}