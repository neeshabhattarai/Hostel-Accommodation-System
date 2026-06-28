using AutoMapper;
using Hostel_Accomodation_System.Application.Booking.Queries.GetAllRecommendation;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;

namespace Hostel_Accomodation_System.Application.Services;

public class SmartRoomAllocationService(IMapper mapper) : ISmartAllocationServices
{
    public List<RoomRecommendationDto> AllocateRoom(
        List<Room> rooms,
        GetAllRecommendationCommand request,
        List<Domain.Entities.Booking> bookings)
    {
        // Step 1: Only open rooms
        var availableRooms = rooms
            .Where(r => r.Room_Status == Status.Open)
            .ToList();

        // Step 2: Same hostel (mandatory)
        if (!string.IsNullOrWhiteSpace(request.HostelId))
        {
            availableRooms = availableRooms
                .Where(r => r.HostelId == request.HostelId)
                .ToList();
        }

        // Step 3: Capacity (mandatory)
        if (request.NumberOfGuests > 0)
        {
            availableRooms = availableRooms
                .Where(r => r.Capacity >= request.NumberOfGuests)
                .ToList();
        }

        // Step 4: Remove already booked rooms
        availableRooms = availableRooms
            .Where(room =>
                !bookings.Any(b =>
                    b.RoomId == room.Room_Id &&
                    b.BookingStatus == BookingStatus.Confirmed &&
                    request.CheckInDate < b.CheckOutDate &&
                    request.CheckOutDate > b.CheckInDate))
            .ToList();
        var mapperRooms = mapper.Map<List<ReadRoomDTO>>(availableRooms);

        // Step 5: Calculate percentage and sort
        return mapperRooms.Select(room => new RoomRecommendationDto
            {
                Room =room,
                MatchPercentage = CalculateMatchPercentage(room, request)
            })
            .OrderByDescending(x => x.MatchPercentage)
            .ToList();
    }

    private int CalculateMatchPercentage(
        ReadRoomDTO room,
        GetAllRecommendationCommand request)
    {
        double score = 0;

        // ==========================
        // 30% Room Type
        // ==========================
        if (string.IsNullOrWhiteSpace(request.PreferredRoomType))
        {
            score += 30;
        }
        else if (room.RoomType == request.PreferredRoomType)
        {
            score += 30;
        }

        // ==========================
        // 30% Budget
        // ==========================
        if (request.MaximumBudget <= 0)
        {
            score += 30;
        }
        else if (room.Room_Price <= request.MaximumBudget)
        {
            score += 30;
        }
        else
        {
            // Partial score if over budget
            double ratio = (double)request.MaximumBudget / room.Room_Price;
            score += ratio * 30;
        }

        // ==========================
        // 20% Free Beds
        // ==========================
        if (room.Capacity > 0)
        {
            double freeBedRatio =
                (double)(room.Capacity - room.CurrentOccupancy) /
                room.Capacity;

            score += freeBedRatio * 20;
        }

        // ==========================
        // 20% Lower Price
        // ==========================
        const double maxExpectedPrice = 10000;

        double priceRatio =
            Math.Max(0, (maxExpectedPrice - room.Room_Price) / maxExpectedPrice);

        score += priceRatio * 20;

        return (int)Math.Round(Math.Min(score, 100));
    }
}