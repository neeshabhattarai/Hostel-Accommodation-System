using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_Sytem.Application.Payment.Command.CreatePayment;
using Hostel_Accomodation_Sytem.Application.Payment.Command.DeletePayment;
using Hostel_Accomodation_Sytem.Application.Payment.Queries.GetAllPayments;
using Hostel_Accomodation_Sytem.Application.Payment.Queries.GetPaymentById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Hostel_Accomodation_System.Controller;
[ApiController]
[Route("api/[action]")]
[Authorize]
public class PaymentController(IMediator mediator,UserManager<User> userManager):ControllerBase
{
    
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllPayments([FromQuery] GetAllPaymentCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }
    
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaymentById([FromRoute] string id)
    {
        var result= await mediator.Send(new GetPaymentByIdCommand(id));
        return Ok(result);
    }
    [HttpPost]
    public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentCommand command)
    {
      var customer=await  userManager.FindByEmailAsync(command.CustomerEmail);
      if (customer == null)
      {
          return BadRequest();
      }
      command.CustomerId = customer.Id;
        var id =await mediator.Send(command);
        return CreatedAtAction(null, new { id }, command);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePayment([FromRoute] string id)
    {
        var result= await mediator.Send(new DeletePaymentCommand(id));
        if (result == false)
        {
            return NotFound();
        }
    
        return NoContent();
    }
    
}