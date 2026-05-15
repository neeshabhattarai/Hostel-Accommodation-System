using Hostel_Accomodation_Sytem.Application.Hostel.Queries.GetAllHostel;
using NUnit.Framework;

namespace Hostel_Accomodation_Sytem.Application.UnitTest.Hostel.Queries.GetAllHostel;
[TestFixture]
public class GetAllHostelValidationTest
{
 private GetAllHostelCommadValidation _hostelCommadValidation {get; set;}
 [SetUp]
 public void Setup()
 {
  _hostelCommadValidation = new GetAllHostelCommadValidation();
 }

 [Test]
 public void GetAllHostelCommandIsValid_WithValidCommand_ShouldReturnSuccess()
 {
 var result= _hostelCommadValidation.Validate(new GetAllHostelCommand
  {
   _pageNumber = 1,
   _pageSize = 5
  });
Assert.That(result.IsValid, Is.True);  
Assert.That(result.Errors.Count, Is.EqualTo(0));
 }
 [Test]
 public void GetAllHostelCommandIsValid_WithInvalidCommand_ShouldReturnSuccess()
 {
  var result= _hostelCommadValidation.Validate(new GetAllHostelCommand
  {
   _pageNumber = -1,
   _pageSize = -5
  });
  Assert.That(result.IsValid, Is.False);  
  Assert.That(result.Errors.Count, Is.EqualTo(2));
 }
}