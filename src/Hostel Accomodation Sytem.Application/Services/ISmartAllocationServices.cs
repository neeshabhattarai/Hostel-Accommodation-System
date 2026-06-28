using Hostel_Accomodation_System.Application.Booking.Queries.GetAllRecommendation;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;

namespace Hostel_Accomodation_System.Domain.Repository;

public interface ISmartAllocationServices
{
    List<RoomRecommendationDto?> AllocateRoom(
        List<Room> rooms,
        GetAllRecommendationCommand request,
        List<Booking> bookings);
}