using AutoMapper;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.CreateBooking;

public class CreateBookingHandler(IMapper mapper,IUnitofWork unitOfWork):IRequestHandler<CreateBookingCommand,string>
{
    public async Task<string> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var bookingResult = mapper.Map<Hostel_Accomodation_System.Domain.Entities.Booking>(request);
        try
        {
           await unitOfWork.Booking.AddBooking(bookingResult);
           await  unitOfWork.BeginTransaction(cancellationToken);
           await unitOfWork.SaveChangesAsync(cancellationToken);
           var payment = new Payments
           {
            BookingId =  bookingResult.BookingId,
            CustomerId = bookingResult.CustomerId,
           };
          await unitOfWork.Payment.AddPayment(payment);
          await unitOfWork.SaveChangesAsync(cancellationToken);
          var transaction = new Hostel_Accomodation_System.Domain.Entities.Transaction
          {
            Remarks = request.Remarks,
            PaymentId = payment.PaymentId,
            BookingId = bookingResult.BookingId,
          };
          await unitOfWork.Transaction.AddTransaction(transaction);
          await unitOfWork.SaveChangesAsync(cancellationToken);
          await unitOfWork.CommitTransaction(cancellationToken);
          return bookingResult.BookingId;
          
        }
        catch (Exception ex)
        {
            await unitOfWork.RollbackTransaction(cancellationToken);
            return ex.Message;
        }
         ;
    }
}