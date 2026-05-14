using Hostel_Accomodation_System.Domain.Entities;

namespace Hostel_Accomodation_System.Domain.Repository;

public interface ICustomer
{
    Task<(List<Customer> customers, int count)> GetAllCustomer(int pageNumber, int pageSize, string? search,
        string? sortBy, string direction);
    Task<Customer?> GetCustomerById(string id);
    Task<string> AddCustomer(Customer customer);
    Task<Customer?> UpdateCustomer(Customer customer);
    Task DeleteCustomer(Customer customer);
}