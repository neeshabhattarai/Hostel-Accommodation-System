using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_Sytem.Application.Transaction.Command.CreateTransaction;
using Hostel_Accomodation_Sytem.Application.Transaction.Command.DeleteTransaction;
using Hostel_Accomodation_Sytem.Application.Transaction.Queries.GetAllTransaction;
using Hostel_Accomodation_Sytem.Application.Transaction.Queries.GetTransactionById;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Hostel_Accomodation_System.Controller;
[ApiController]
[Route("api/[action]")]
public class TransactionController(IMediator mediator,UserManager<User> userManager):ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionCommand command)
    {
        var customer= await userManager.FindByEmailAsync(command.CustomerEmail);
        if (customer == null)
        {
            return BadRequest();
        }
        command.CustomerId = customer.Id;
        var id =await mediator.Send(command);
        return CreatedAtAction(null, new { id }, command);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTransactionById([FromRoute] string id)
    {
      var result= await mediator.Send(new GetTransactionByIdCommand(id));
      return Ok(result);
    }
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTransactionById([FromRoute] string id)
    {
        var result= await mediator.Send(new DeleteTransactionCommand(id));
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllTransactions([FromQuery] GetAllTransactionCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }
}