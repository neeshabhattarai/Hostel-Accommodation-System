using System.Runtime.InteropServices.JavaScript;
using AutoMapper;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using Hostel_Accomodation_Sytem.Application.Transaction.Command.CreateTransaction;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Payment.Command.CreatePayment;

public class CreatePaymentHandler(
    IUnitofWork unitofWork,
    IMapper mapper
) : IRequestHandler<CreatePaymentCommand, string>
{
    public async Task<string> Handle(
        CreatePaymentCommand request,
        CancellationToken cancellationToken
    )
    {
        // CHECK BOOKING EXISTS
        var booking =
            await unitofWork.Booking.GetBookingById(
                request.BookingId
            );

        if (booking == null)
        {
            throw new Exception("Booking not found");
        }
        // CHECK PAYMENT ALREADY EXISTS
        // IMPORTANT FIX FOR:
        // 23505 duplicate key violates IX_Payments_BookingId

        var existingPayment =
            await unitofWork.Payment.GetPaymentByBookingId(
                request.BookingId
            );

        // IF PAYMENT EXISTS -> RETURN EXISTING ID
        if (existingPayment != null)
        {
            return existingPayment.PaymentId;
        }

        // CREATE PAYMENT
        var payment = mapper.Map<Payments>(request);

        payment.PaymentId =
            Guid.NewGuid().ToString();

        payment.BookingId =
            request.BookingId;

        payment.PaymentStatus =
            PaymentStatus.Paid;
        

        try
        {
            unitofWork.BeginTransaction(cancellationToken);
            // ADD PAYMENT
            await unitofWork.Payment.AddPayment(
                payment
            );

            // UPDATE BOOKING STATUS
            booking.PaymentStatus =
                PaymentStatus.Paid;

            booking.BookingStatus =
                BookingStatus.Confirmed;
           var roomDetail= await unitofWork.Room.GetRoomById(booking.RoomId);
           roomDetail.CurrentOccupancy=roomDetail.CurrentOccupancy+request.Guest;
           await unitofWork.Room.UpdateRoom(roomDetail);
           await unitofWork.SaveChangesAsync(cancellationToken);
           
            // SAVE
            await unitofWork.SaveChangesAsync(
                cancellationToken
            );
            var transaction = new CreateTransactionCommand
            {
                BookingId = request.BookingId,
                PaymentId = payment.PaymentId,
                CustomerId = request.CustomerId,
                Remarks = "Successfulll",
            };
            await unitofWork.Transaction.AddTransaction(mapper.Map<Hostel_Accomodation_System.Domain.Entities.Transaction>(transaction));
            await unitofWork.CommitTransaction(cancellationToken);

            return payment.PaymentId;
        }
        catch (Exception ex)
        {
            await unitofWork.RollbackTransaction(cancellationToken);
            Console.WriteLine(ex);

            throw new Exception(
                ex.InnerException?.Message ??
                ex.Message
            );
        }
    }
}