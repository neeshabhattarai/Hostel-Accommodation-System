using AutoMapper;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.CreateBooking;

public class CreateBookingHandler(
    IMapper mapper,
    IUnitofWork unitOfWork,
    IStripePayment _payment
) : IRequestHandler<CreateBookingCommand, object>
{public async Task<object> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var room = await unitOfWork.Room.GetRoomById(request.RoomId);

        if (room == null)
            throw new Exception("Room Not Found");
        if(request.CustomerId==null)
        {
            throw new Exception("Customer Id Not Found");
        }
        
        var booking = new Hostel_Accomodation_System.Domain.Entities.Booking
        {
            BookingId = Guid.NewGuid().ToString(),
            CustomerId = request.CustomerId,
            RoomId = request.RoomId,

            NoofNights = request.NoofNights, // FIXED NAME

            CheckInDate = DateTime.SpecifyKind(DateTime.Parse(request.CheckInDate),DateTimeKind.Utc),
            CheckOutDate = DateTime.SpecifyKind(DateTime.Parse(request.CheckOutDate),DateTimeKind.Utc),

            TotalPayments = request.TotalPayments,

            PaymentStatus = PaymentStatus.Pending,
            BookingStatus = BookingStatus.Pending,

            BookingDate = DateTime.UtcNow
        };

        await unitOfWork.Booking.AddBooking(booking);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Stripe AFTER DB save (OK for your architecture)
        var sessionId = await _payment.CreatePaymentIntent(
            amount: booking.TotalPayments,
            bookingId: booking.BookingId,
            roomId: request.RoomId,
            nights: request.NoofNights,
            checkIn: DateTime.Parse(request.CheckInDate),
            checkOut: DateTime.Parse(request.CheckOutDate),
            roomPrice: room.Room_Price
        );

        return new
        {
            bookingId = booking.BookingId,
            sessionId
        };
    }
}