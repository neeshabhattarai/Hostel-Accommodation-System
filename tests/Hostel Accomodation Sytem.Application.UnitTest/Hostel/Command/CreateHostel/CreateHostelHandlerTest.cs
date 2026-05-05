using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Hostel.Command.CreateHostel;
using Moq;
using NUnit.Framework;

namespace Hostel_Accomodation_Sytem.Application.UnitTest.Hostel.Command.CreateHostel;
[TestFixture]
public class CreateHostelHandlerTest
{
    public Mock<IMapper> _mapper { get; set; }
    public Mock<IHostel> _hostel { get; set; }
    public CreateHostelHandler _createHostelHandler { get; set; }
    [SetUp]
    public void Setup()
    {
        _mapper = new Mock<IMapper>();
        _hostel = new Mock<IHostel>();
       _createHostelHandler= new (_hostel.Object,_mapper.Object);
    }
    [Test]
    public async Task CreateHostelHandler_WithEmptyBody_ShouldReturnNull()
    {
        
       var result=await _createHostelHandler.Handle(new CreateHostelCommand(),CancellationToken.None);
       Assert.That(result,Is.Null);
       _hostel.Verify(x=>x.AddHostel(It.IsAny<Hostel_Accomodation_System.Domain.Entities.Hostel>()), Times.Once);
       _mapper.Verify(x=>x.Map<Hostel_Accomodation_System.Domain.Entities.Hostel>(It.IsAny<CreateHostelCommand>()), Times.Once);
    }

    [Test]
    public async Task CreateHostelHandler_MapperNotConfigure_ShouldThrowException()
    {
        _mapper.Setup(x=>x.Map<Hostel_Accomodation_System.Domain.Entities.Hostel>(It.IsAny<CreateHostelCommand>())).Throws(new Exception("Mapper not configure"));
        var command = new CreateHostelCommand
        {
            Address = "123 Main Street",
            Name = "Hostel",
            PhoneNumber = "088888888",
        };
        var result=Assert.ThrowsAsync<Exception>(async ()=>await _createHostelHandler.Handle(command,CancellationToken.None));
        _hostel.Verify(x=>x.AddHostel(It.IsAny<Hostel_Accomodation_System.Domain.Entities.Hostel>()), Times.Never);
        _mapper.Verify(x=>x.Map<Hostel_Accomodation_System.Domain.Entities.Hostel>(It.IsAny<CreateHostelCommand>()), Times.Once);
        Assert.That(result.Message,Is.EqualTo("Mapper not configure"));
    }
    
}