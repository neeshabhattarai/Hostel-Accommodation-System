using AutoMapper;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_Sytem.Application.Booking.Command.CreateBooking;
using Hostel_Accomodation_Sytem.Application.Booking.Command.UpdateBooking;

namespace Hostel_Accomodation_Sytem.Application.Booking.Mapper;

public class BookingMapper:Profile
{
    public BookingMapper()
    {
        CreateMap<CreateBookingCommand, Hostel_Accomodation_System.Domain.Entities.Booking>();
        CreateMap<UpdateBookingCommand, Hostel_Accomodation_System.Domain.Entities.Booking>();
        CreateMap<Hostel_Accomodation_System.Domain.Entities.Booking, ReadBookingDTO>()
            .ForMember(c=>c.BookingStatus,opt
                =>opt.MapFrom(c=>c.BookingStatus))
            .ForMember(c=>c.CustomerName,r=>r.MapFrom(o=>o.Customer.Email));
        CreateMap<Hostel_Accomodation_System.Domain.Entities.Booking, BookingDTO>().ForMember(x=>x.CustomerName,opt=>opt.MapFrom(o=>o.Customer.Email));
    }
}