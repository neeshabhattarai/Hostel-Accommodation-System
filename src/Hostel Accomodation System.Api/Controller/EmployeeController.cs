using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_Sytem.Application.Employee.Command.CreateEmployee;
using Hostel_Accomodation_Sytem.Application.Employee.Command.DeleteEmployee;
using Hostel_Accomodation_Sytem.Application.Employee.Queries.GetAllEmployee;
using Hostel_Accomodation_Sytem.Application.Employee.Queries.GetEmployeeById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Hostel_Accomodation_System.Controller;
[ApiController]
[Route("/api/[action]")]
[Authorize]
public class EmployeeController(IMediator mediator,UserManager<User> userManager):ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllEmployee([FromQuery] GetAllEmployeeCommand employeeCommand)
    {
        var allEmployee=await mediator.Send(employeeCommand);
        return Ok(allEmployee);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployeeByIdAsync([FromRoute] string id)
    {
      var employee=await  mediator.Send(new GetEmployeeByIdCommand(id));
      return Ok(employee);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> DeleteEmployee([FromRoute] string id)
    {
        var employee=await  mediator.Send(new DeleteEmployeeCommand(id));
        if (employee == false)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpPost]
    public async Task<IActionResult> CreateEmployeeAsync([FromBody] CreateEmployeeCommand employeeCommand)
    {
        var user =await userManager.FindByEmailAsync(employeeCommand.Email);
        if (user == null)
        {
            return BadRequest();
        }
        employeeCommand.user = user;
        var response= await mediator.Send(employeeCommand);
        return CreatedAtAction(null,new {id=response},employeeCommand);
    }
    
}