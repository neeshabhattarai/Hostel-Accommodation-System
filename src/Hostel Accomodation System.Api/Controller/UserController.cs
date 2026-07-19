using System.Net;
using System.Security.Claims;
using Hostel_Accomodation_System.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Service;
using Hostel_Accomodation_System.Token;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
namespace Hostel_Accomodation_System.Controller;
[ApiController]
[Route("api/[action]")]
public class UserController:ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IEmail _emailSender;
    private readonly IToken _tokens;
    private readonly IGenerateToken _generateToken;


    public UserController(UserManager<User> userManager,RoleManager<IdentityRole> roleManager,SignInManager<User> signInManager,IEmail emailSender,IToken tokens,IGenerateToken generateToken)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
        _emailSender = emailSender;
        _tokens = tokens;
        _generateToken = generateToken;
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
            EmailConfirmed = true,
            UserName = user.Email,
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
        };
       var result = await _userManager.CreateAsync(addUser, user.Password);
       if (result.Succeeded)
       {
           await _userManager.SetTwoFactorEnabledAsync(addUser,true);
          var results= await AddRole(addUser.Email, user.Role);
          if (results == null)
          {
              return BadRequest();
          }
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

       var result= await _signInManager.PasswordSignInAsync(userEmail, user.Password, false,false);
       if (result.Succeeded)
       {
           return Ok("User login successful");
       }
       else
       {
           if (result.RequiresTwoFactor)
           {
               var validateToken=await _userManager.GenerateTwoFactorTokenAsync(userEmail,"Email");
              var token=await _generateToken.Token(userEmail);
              await _emailSender.SendVerificationEmailAsync(user.Email,$"Your token is {validateToken}","Verification Token");
             return Ok(token); 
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
    

    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginUser user)
    {
        var userWithEmail = await _userManager.FindByEmailAsync(user.Email);
        if (userWithEmail == null)
        {
            return Unauthorized();
        }

        var result = await _userManager.CheckPasswordAsync(userWithEmail, user.Password);
        if (!result)
        {
            return Unauthorized();
        }
        var token = await _generateToken.Token(userWithEmail);
        var refreshToken = new GenerateRefreshToken().GenerateToken();
        
       await _tokens.SaveToken(userWithEmail.Id,DateTime.UtcNow.AddDays(1),refreshToken);
        Response.Cookies.Append("refreshToken", refreshToken,new CookieOptions{Expires = DateTime.UtcNow.AddDays(1),HttpOnly = true,Secure=true});
        return Ok(new
        {
            token,
            Expires=DateTime.Now.AddMinutes(5)
        });
    }

    [HttpPost]
    public async Task<IActionResult> Refresh()
    {
        var token=Request.Cookies["refreshToken"];
        var refreshToken =await _tokens.FindToken(token);
        if (refreshToken == null || refreshToken.Expires<DateTime.UtcNow || refreshToken.IsRevoked || refreshToken.IsUsed)
        {
            return Unauthorized();
        }
        refreshToken.IsUsed=true;
        refreshToken.IsRevoked=true;
       await _tokens.UpdateToken(refreshToken);
       var user = await _userManager.FindByIdAsync(refreshToken.UserId);
       if (user == null)
       {
           return Unauthorized();
       }
       var accesstoken = await _generateToken.Token(user);
       var newRefreshToken = new GenerateRefreshToken().GenerateToken();
       await _tokens.SaveToken(user.Id,DateTime.UtcNow.AddDays(1),newRefreshToken);
       Response.Cookies.Append("refreshToken",newRefreshToken,new CookieOptions{HttpOnly =  true,Secure=true,Expires = DateTime.UtcNow.AddDays(1)});
       return Ok(new
           {
               accesstoken,
               Expires = DateTime.UtcNow.AddMinutes(30)
           }
       );


    }
    
    [Authorize]
    [HttpPatch]
    public async Task<IActionResult> UpdateUser(UpdateUser userUpdate)
    {
        var userId=User.Claims.FirstOrDefault(x => x.Type==ClaimTypes.NameIdentifier);
        if (userId==null)
        {
            return Unauthorized();
        }
        var user=await _userManager.FindByIdAsync(userId.Value);
        user.FirstName = userUpdate.FirstName;
        user.LastName = userUpdate.LastName;
        user.Address=userUpdate.Address;
        user.Email=userUpdate.Email;
        user.PhoneNumber=userUpdate.PhoneNumber;
        if (userUpdate.Password != null)
        { 
           var result1= await _userManager.ChangePasswordAsync(user,userUpdate.OldPassword,userUpdate.Password);
           if (result1.Errors.Any())
           {
               return BadRequest(result1.Errors);
           }
        }
        // user.PasswordHash=new PasswordHasher<string>().HashPassword(userUpdate.Password,userUpdate.Password);
       var result= await _userManager.UpdateAsync(user);
       
       
       if (result.Succeeded)
       {
           user.PasswordHash = null;
           // user.PasswordHash = null;
           return Ok(user);
       }
       return BadRequest(result.Errors);
    }

    private async Task<string?> AddRole(string email,string roleTo)
    {
        string[] roleCollection = ["Helper".ToLower(), "Manager".ToLower(), "Student".ToLower(), "Admin".ToLower()];
        var userWithEmail = await _userManager.FindByEmailAsync(email);
        if (userWithEmail == null)
        {
            return null;
        }

        if (!roleCollection.Contains(roleTo.ToLower()))
        {
            throw new Exception("Requested role not found");
        }

        foreach (var role in roleCollection)
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var identifiedRole = await _roleManager.GetRoleNameAsync(new IdentityRole(roleTo.ToLower()));
        if (identifiedRole == null)
        {
            return null;
        }

        var result = await _userManager.AddToRoleAsync(userWithEmail, identifiedRole);
        if (result.Succeeded)
        {
            return "Role assigned successfully";

        }
        throw new Exception(result.Errors.ToString());
    }
}