using AutoMapper;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_Sytem.Application.Payment.Command.CreatePayment;
using Hostel_Accomodation_Sytem.Application.Payment.DTO;

namespace Hostel_Accomodation_Sytem.Application.Payment.Mapper;

public class PaymentMapper:Profile
{
    public PaymentMapper()
    {
        CreateMap<CreatePaymentCommand, Payments>();
        CreateMap<Payments, ReadPaymentDTO>();
    }
}