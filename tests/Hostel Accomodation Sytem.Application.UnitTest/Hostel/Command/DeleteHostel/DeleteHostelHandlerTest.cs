using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Hostel.Command.DeleteHostel;
using Moq;
using NUnit.Framework;

namespace Hostel_Accomodation_Sytem.Application.UnitTest.Hostel.Command.DeleteHostel;
[TestFixture]
public class DeleteHostelHandlerTest
{
    public DeleteHostelHandler deleteHostelHandler { get; set; }
    public Mock<IHostel> mockHostel { get; set; }
    [SetUp]
    public void Setup()
    {
        mockHostel = new Mock<IHostel>();
        deleteHostelHandler = new(mockHostel.Object);
    }

    [Test]
    public async Task DeleteHostelCommand_WithoutId_ShouldReturnFalse()
    {
        var deleteHostelCommand = new DeleteHostelCommand(null);
        var result=await deleteHostelHandler.Handle(deleteHostelCommand, CancellationToken.None);
        Assert.IsFalse(result);
    }
    [Test]
    public async Task DeleteHostelCommand_WithId_ShouldReturnTrue()
    {
        var hostelData = new Hostel_Accomodation_System.Domain.Entities.Hostel
        {
            Address = "testt",
            Employees = null,
            HostelId = "22",
        };
        mockHostel.Setup(x => x.GetHostelById(It.IsAny<string>())).ReturnsAsync(hostelData);
        mockHostel.Setup(x=>x.DeleteHostel(It.IsAny<Hostel_Accomodation_System.Domain.Entities.Hostel>())).Returns(Task.CompletedTask);
        var deleteHostelCommand = new DeleteHostelCommand("22");
        var result=await deleteHostelHandler.Handle(deleteHostelCommand, CancellationToken.None);
        Assert.True(result);
    }
    
}