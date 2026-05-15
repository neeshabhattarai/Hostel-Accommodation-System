using Hostel_Accomodation_Sytem.Application.Hostel.Command.DeleteHostel;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace Hostel_Accomodation_Sytem.Application.UnitTest.Hostel.Command.DeleteHostel;
[TestFixture]
public class DeleteHostelValidationTest
{
    public DeleteHostelValidator deleteHostelValidator;
    [SetUp]
    public void Setup()
    {
        deleteHostelValidator = new();
    }
    [Test]
    public void DeleteHostel_WithoutId_ShouldReturnError()
    {
        var deleteHostelCommand = new DeleteHostelCommand(null);
      var result=  deleteHostelValidator.Validate(deleteHostelCommand);
      Assert.False(result.IsValid);
      Assert.AreEqual(result.Errors.Count(), 1);
    }
    [Test]
    public void DeleteHostel_WithId_ShouldReturnSuccess()
    {
        var deleteHostelCommand = new DeleteHostelCommand("22");
        var result=  deleteHostelValidator.Validate(deleteHostelCommand);
        Assert.True(result.IsValid);
        Assert.AreEqual(result.Errors.Count(), 0);
    }
}