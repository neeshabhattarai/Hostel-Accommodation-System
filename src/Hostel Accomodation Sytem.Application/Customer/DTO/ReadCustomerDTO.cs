using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using Hostel_Accomodation_Sytem.Application.Transaction.DTO;

namespace Hostel_Accomodation_Sytem.Application.Customer.DTO;

public class ReadCustomerDTO
{
    public List<ReadRoomDTO> Rooms { get; set; }
    public List<ReadTransactionDTO> Transactions { get; set; }
}