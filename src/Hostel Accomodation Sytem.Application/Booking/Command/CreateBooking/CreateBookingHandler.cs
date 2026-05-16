using AutoMapper;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.CreateBooking;

public class CreateBookingHandler(IMapper mapper,IUnitofWork unitOfWork,IStripePayment _payment):IRequestHandler<CreateBookingCommand,string>
{
    public async Task<string> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        await  unitOfWork.BeginTransaction(cancellationToken);
        var roomDetails=await unitOfWork.Room.GetRoomById(request.RoomId);
        if (roomDetails == null)
        {
            return null;
        }
        
        
        try
        {
           
            var Booking = new Hostel_Accomodation_System.Domain.Entities.Booking
            {
                BookingId = Guid.NewGuid().ToString(),
                CustomerId = request.CustomerId,
                NoOfNights = request.NoOfNights,
                CheckInDate = request.CheckInDate,
                CheckOutDate = request.CheckOutDate,
                TotalPayments = request.TotalPayments,
                PaymentStatus = PaymentStatus.Pending,
                BookingDate = request.BookingDate,
                BookingStatus = BookingStatus.Pending,
            };
             roomDetails.Bookings.Add(Booking);
           await unitOfWork.Booking.AddBooking(Booking);
           await unitOfWork.SaveChangesAsync(cancellationToken);
           var payment = new Payments
           {
            BookingId =  Booking.BookingId,
            CustomerId = request.CustomerId,
            PaymentId = Guid.NewGuid().ToString(),
            PaymentStatus = PaymentStatus.Pending,
            
           };
          await unitOfWork.Payment.AddPayment(payment);
          await unitOfWork.SaveChangesAsync(cancellationToken);
         var clientsecret=await _payment.CreatePaymentIntent(Booking.TotalPayments, Booking.BookingId);
          await unitOfWork.SaveChangesAsync(cancellationToken);
          await unitOfWork.CommitTransaction(cancellationToken);
          return clientsecret;
          
        }
        catch (Exception ex)
        {
            await unitOfWork.RollbackTransaction(cancellationToken);
            throw new Exception(ex.Message);
        }
         ;
    }
}