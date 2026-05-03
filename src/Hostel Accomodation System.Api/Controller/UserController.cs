using Hostel_Accomodation_System.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Hostel_Accomodation_System.Controller;
[ApiController]
[Route("api/[controller]/[action]")]
public class UserController:ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IEmail _emailSender;

    public UserController(UserManager<User> userManager,SignInManager<User> signInManager,IEmail emailSender)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailSender = emailSender;
    }
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] AddUser user)
    {
        var addUser = new User
        {
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Gender = user.Gender,
            UserName = user.Email,
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
        };
       var result = await _userManager.CreateAsync(addUser, user.Password);
       if (result.Succeeded)
       {
           await _userManager.SetTwoFactorEnabledAsync(addUser, true);
           return Ok("User created");
       }
       return BadRequest(result.Errors);
    }
    [HttpPost]
    public async Task<IActionResult> LoginUser([FromBody] LoginUser user)
    {
        var userEmail = await _userManager.FindByEmailAsync(user.Email);
        if (userEmail == null)
        {
            return BadRequest("Invalid Credentials");
        }

       var result= await _signInManager.CheckPasswordSignInAsync(userEmail, user.Password, false);
       if (result.Succeeded)
       {
           return Ok("User login successful");
       }
       else
       {
           if (result.RequiresTwoFactor)
           {
               var token=await _userManager.GenerateTwoFactorTokenAsync(userEmail,"Email");
               
              await _emailSender.SendVerificationEmailAsync(user.Email,$"Your token is {token}","Verification Token");
              return Ok("Check your email to confirm");
           }
       }
      return BadRequest("Invalid credentials");
    }
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> ValidateUser([FromQuery] string token)
    {
        var user = User;
        var userEmail=await _userManager.GetUserAsync(user);
        if (user == null)
        {
            return Unauthorized();
        }

        var result=await _userManager.VerifyTwoFactorTokenAsync(userEmail, "Email", token);
        if (!result)
        {
            return BadRequest("Invalid credentials");
        }
        return Ok("Authenticated successfully");
    }
}