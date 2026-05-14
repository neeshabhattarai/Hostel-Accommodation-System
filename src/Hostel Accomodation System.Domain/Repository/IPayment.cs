using Hostel_Accomodation_System.Domain.Entities;

namespace Hostel_Accomodation_System.Domain.Repository;

public interface IPayment
{
    Task<(List<Payments>,int)> GetAllPayments(string? search, int pageNumber, int pageSize, string? orderBy,
        string direction);
    Task<Payments?> GetPaymentById(string id);
    Task<string> AddPayment(Payments payments);
    Task DeletePayment(Payments payments);
}