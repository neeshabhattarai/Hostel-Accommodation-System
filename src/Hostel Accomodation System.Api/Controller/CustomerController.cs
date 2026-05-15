// using Hostel_Accomodation_Sytem.Application.Customer.Command.CreateCustomer;
// using Hostel_Accomodation_Sytem.Application.Customer.Command.DeleteCustomer;
// using Hostel_Accomodation_Sytem.Application.Customer.Command.UpdateCustomer;
// using Hostel_Accomodation_Sytem.Application.Customer.Queries.GetAllCustomer;
// using Hostel_Accomodation_Sytem.Application.Customer.Queries.GetCustomerById;
// using MediatR;
// using Microsoft.AspNetCore.Mvc;
//
// namespace Hostel_Accomodation_System.Controller;
// [ApiController]
// [Route("api/[action]")]
// public class CustomerController(IMediator mediator):ControllerBase
// {
//     [HttpPost]
//     public async Task<IActionResult> CreateCustomer([FromBody]CreateCustomerCommand  command)
//     {
//         var id =await mediator.Send(command);
//         return CreatedAtAction(null, new { id }, command);
//     }
//
//     [HttpGet("{id}")]
//     [ProducesResponseType(StatusCodes.Status200OK)]
//     public async Task<IActionResult> GetCustomerById([FromRoute] string id)
//     {
//         var result= await mediator.Send(new GetCustomerByIdCommand(id));
//         return Ok(result);
//     }
//     [HttpDelete("{id}")]
//     [ProducesResponseType(StatusCodes.Status204NoContent)]
//     [ProducesResponseType(StatusCodes.Status404NotFound)]
//     public async Task<IActionResult> DeleteCustomerById([FromRoute] string id)
//     {
//         var result= await mediator.Send(new DeleteCustomerByIdCommand(id));
//         if (result == false)
//         {
//             return NotFound();
//         }
//
//         return NoContent();
//     }
//     [HttpGet]
//     [ProducesResponseType(StatusCodes.Status200OK)]
//     public async Task<IActionResult> GetAllCustomer([FromQuery] GetAllCustomerCommand command)
//     {
//         var result = await mediator.Send(command);
//         return Ok(result);
//     }
//     [HttpPatch("{id}")]
//     [ProducesResponseType(StatusCodes.Status200OK)]
//     public async Task<IActionResult> UpdateCustomerById([FromRoute] string id,[FromBody]UpdateCustomerCommand command)
//     {
//         command.Id = id;
//         var result = await mediator.Send(command);
//         return Ok(result);
//     }
//     
// }