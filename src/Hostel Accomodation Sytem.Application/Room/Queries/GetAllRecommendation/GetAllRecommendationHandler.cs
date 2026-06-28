using AutoMapper;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using MediatR;

namespace Hostel_Accomodation_System.Application.Booking.Queries.GetAllRecommendation;

public interface IGetAllRecommendationHandler
{
    Task<List<RoomRecommendationDto?>> Handle(GetAllRecommendationCommand request);
}

public class GetAllRecommendationHandler(IRoom Room,IMapper Mapper,IBooking Booking,ISmartAllocationServices smartAllocationServices):IGetAllRecommendationHandler
{
    
    public async Task<List<RoomRecommendationDto?>> Handle(GetAllRecommendationCommand request)
    {
        var getAllRooms = await Room.GetAllRoomtoReccomend();
        var getAllBooking = await Booking.GetAllBookingForRecommend();
        var getAllRoom =  smartAllocationServices.AllocateRoom(getAllRooms,request,getAllBooking);
        return getAllRoom;
    }
}