using System.Runtime.CompilerServices;
using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Hostel.Command.UpdateHostel;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;

namespace Hostel_Accomodation_Sytem.Application.UnitTest.Hostel.Command.UpdateHostel;

public class UpdateHostelHandlerTest
{
    private UpdateHostelHandler _handler { get; set; }
    private Mock<IHostel> hostelMock { get; set; }
    private Mock<IMapper> mapper { get; set; }
    
    [SetUp]
    public void Setup()
    {
        hostelMock = new Mock<IHostel>();
        mapper = new Mock<IMapper>();
        _handler = new(hostelMock.Object,mapper.Object);
    }

    [Test]
    public async Task UpdateHostelHandler_WithEmptyInput_ShouldReturnNull()
    {
        mapper.Setup(x => x.Map<Hostel_Accomodation_System.Domain.Entities.Hostel>(It.IsAny<UpdateHostelCommand>()))
            .Returns((Hostel_Accomodation_System.Domain.Entities.Hostel)null);
        hostelMock.Setup(x=>x.UpdateHostel(It.IsAny<Hostel_Accomodation_System.Domain.Entities.Hostel>())).ReturnsAsync((Hostel_Accomodation_System.Domain.Entities.Hostel?)null);
     var result=await  _handler.Handle(
            new UpdateHostelCommand(),CancellationToken.None);
     Assert.That(result, Is.Null);
     mapper.Verify(x=>x.Map<Hostel_Accomodation_System.Domain.Entities.Hostel>(It.IsAny<UpdateHostelCommand>()), Times.Once);
     hostelMock.Verify(x=>x.UpdateHostel(It.IsAny<Hostel_Accomodation_System.Domain.Entities.Hostel>()),Times.Once);
     
    }
    [Test]
    public  void UpdateHostelHandler_RepositoryFails_ThrowsException()
    {
        mapper.Setup(x => x.Map<Hostel_Accomodation_System.Domain.Entities.Hostel>(It.IsAny<UpdateHostelCommand>()))
            .Returns(It.IsAny<Hostel_Accomodation_System.Domain.Entities.Hostel>());
        hostelMock.Setup(x=>x.UpdateHostel(It.IsAny<Hostel_Accomodation_System.Domain.Entities.Hostel>())).ThrowsAsync(new Exception("Db connection failure"));
        var result=Assert.ThrowsAsync<Exception>(async ()=>await  _handler.Handle(
            new UpdateHostelCommand(),CancellationToken.None));
        Assert.That(result, Is.TypeOf<Exception>());
        mapper.Verify(x=>x.Map<Hostel_Accomodation_System.Domain.Entities.Hostel>(It.IsAny<UpdateHostelCommand>()), Times.Once);
        hostelMock.Verify(x=>x.UpdateHostel(It.IsAny<Hostel_Accomodation_System.Domain.Entities.Hostel>()),Times.Once);
        mapper.Verify(x=>x.Map<ReadHostelDTO>(It.IsAny<Hostel_Accomodation_System.Domain.Entities.Hostel>()),Times.Never);
     
    }
    [Test]
    public async Task UpdateHostelHandler_WithValidCommand_ShouldReturnHostel()
    {
        var updateCommand = new UpdateHostelCommand
        {
            Address = "test",
            HostelId = "22",
            Name = "test",
            PhoneNumber = "test",
        };
        var hostelData = new Hostel_Accomodation_System.Domain.Entities.Hostel()
        {
            Address = updateCommand.Address,
            HostelId = updateCommand.HostelId,
            Name = updateCommand.Name,
            PhoneNumber = updateCommand.PhoneNumber
        };
        mapper.Setup(x => x.Map<Hostel_Accomodation_System.Domain.Entities.Hostel>(It.IsAny<UpdateHostelCommand>()))
            .Returns(new Hostel_Accomodation_System.Domain.Entities.Hostel
            {
                Address = updateCommand.Address,
                HostelId = updateCommand.HostelId,
                Name = updateCommand.Name,
                PhoneNumber = updateCommand.PhoneNumber
            });
        mapper.Setup(x => x.Map<ReadHostelDTO>(It.IsAny<Hostel_Accomodation_System.Domain.Entities.Hostel>())).Returns(
            new ReadHostelDTO
            {
                Address = updateCommand.Address,
                HostelId = updateCommand.HostelId,
                Name = updateCommand.Name,
            });
        hostelMock.Setup(x=>x.GetHostelById(updateCommand.HostelId)).ReturnsAsync(hostelData);
        hostelMock.Setup(x=>x.UpdateHostel(It.IsAny<Hostel_Accomodation_System.Domain.Entities.Hostel>())).ReturnsAsync(hostelData);
        var result=await  _handler.Handle(updateCommand,CancellationToken.None);
        Assert.That(result, Is.Not.Null);
        mapper.Verify(x=>x.Map<Hostel_Accomodation_System.Domain.Entities.Hostel>(It.IsAny<UpdateHostelCommand>()), Times.Once);
    }
    [Test]
    public async Task UpdateHostelHandler_MapperReturnsNull_ShouldReturnNull()
    {
        ;
        var updateCommand = new UpdateHostelCommand
        {
            Address = "test",
            HostelId = "22",
            Name = "test",
            PhoneNumber = "test",
        };
        var hostelData = new Hostel_Accomodation_System.Domain.Entities.Hostel()
        {
            Address = updateCommand.Address,
            HostelId = updateCommand.HostelId,
            Name = updateCommand.Name,
            PhoneNumber = updateCommand.PhoneNumber
        };
        mapper.Setup(x => x.Map<Hostel_Accomodation_System.Domain.Entities.Hostel>(It.IsAny<UpdateHostelCommand>()))
            .Returns((Hostel_Accomodation_System.Domain.Entities.Hostel)null);
        hostelMock.Setup(x=>x.GetHostelById(updateCommand.HostelId)).ReturnsAsync(hostelData);
        hostelMock.Setup(x=>x.UpdateHostel(It.IsAny<Hostel_Accomodation_System.Domain.Entities.Hostel>())).ReturnsAsync(hostelData);
        var result=await  _handler.Handle(updateCommand,CancellationToken.None);
        Assert.That(result, Is.Null);
        mapper.Verify(x=>x.Map<Hostel_Accomodation_System.Domain.Entities.Hostel>(It.IsAny<UpdateHostelCommand>()), Times.Once);
        mapper.Verify(x=>x.Map<ReadHostelDTO>(It.IsAny<Hostel_Accomodation_System.Domain.Entities.Hostel>()), Times.Once);
        hostelMock.Verify(x=>x.UpdateHostel(It.IsAny<Hostel_Accomodation_System.Domain.Entities.Hostel>()),Times.Once);
    }

}