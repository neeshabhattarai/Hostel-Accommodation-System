using Hostel_Accomodation_Sytem.Application.Hostel.Command.CreateHostel;
using NUnit.Framework;

namespace Hostel_Accomodation_Sytem.Application.UnitTest.Hostel.Command.CreateHostel;
[TestFixture]
public class CreateHostelCommandTest
{ 
    [Test]
 public void HostelWithInValidData_ShouldReturnFailure()
 {
     var command = new Application.Hostel.Command.CreateHostel.CreateHostelCommand
     {
         Address = "test",
         Name = "test",
         PhoneNumber = "test",
     };
     CreateHostelValidator validator = new CreateHostelValidator();
     var result=validator.Validate(command);
     Assert.False(result.IsValid);
     Assert.That(result.Errors.Count>0);
 }  
    [Test]
    public void HostelWithValidData_ShouldReturnSuccess()
    {
        var command = new Application.Hostel.Command.CreateHostel.CreateHostelCommand
        {
            Address = "test",
            Name = "test",
            PhoneNumber = "9800000000",
        };
        CreateHostelValidator validator = new CreateHostelValidator();
        var result=validator.Validate(command);
        Assert.True(result.IsValid);
    }
    [Test]
    public void HostelWithNull_ShouldReturnFailure()
    {
        var command = new Application.Hostel.Command.CreateHostel.CreateHostelCommand
        {
            Address = null,
            Name = null,
            PhoneNumber = null,
        };
        CreateHostelValidator validator = new CreateHostelValidator();
        var result=validator.Validate(command);
        Assert.That(result.Errors.Count>0);
        Assert.That(result.Errors.Any(e=>e.PropertyName=="Name"));
        Assert.That(result.Errors.Any(e=>e.PropertyName=="PhoneNumber"));
        Assert.That(result.Errors.Any(e=>e.PropertyName=="Address"));
    }   
}