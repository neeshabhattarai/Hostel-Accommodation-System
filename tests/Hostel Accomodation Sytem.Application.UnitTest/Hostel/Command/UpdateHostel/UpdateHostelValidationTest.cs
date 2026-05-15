using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Hostel.Command.UpdateHostel;
using Moq;
using NUnit.Framework;

namespace Hostel_Accomodation_Sytem.Application.UnitTest.Hostel.Command.UpdateHostel;
[TestFixture]
public class UpdateHostelValidationTest
{
    public Mock<IHostel> mockHostel;
    public UpdateHostelValidator UpdateHostelValidator { get; set; }
   [SetUp]
    public void Setup()
    {
        UpdateHostelValidator = new UpdateHostelValidator();
        mockHostel = new Mock<IHostel>();
    }

    [Test]
    public void UpdateHostel_WithoutId_ShouldReturnError()
    {
        var updateCommand = new UpdateHostelCommand
        {
            HostelId = null
        };
        var result = UpdateHostelValidator.Validate(updateCommand);
        Assert.IsFalse(result.IsValid);
        Assert.AreEqual(1, result.Errors.Count);
        Assert.AreEqual("HostelId", result.Errors[0].PropertyName);
    }
    [Test]
    public void UpdateHostel_WithId_ShouldReturnSuccess()
    {
        var updateCommand = new UpdateHostelCommand
        {
            HostelId = "22"
        };
        var result = UpdateHostelValidator.Validate(updateCommand);
        Assert.True(result.IsValid);
        Assert.AreEqual(0, result.Errors.Count);
    }
    
}