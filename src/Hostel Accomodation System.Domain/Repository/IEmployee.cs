using Hostel_Accomodation_System.Domain.Entities;

namespace Hostel_Accomodation_System.Domain.Repository;

public interface IEmployee
{
    Task<(List<Employee> employees, int count)> GetAllEmployee(int pageNumber, int pageSize, string? search,
        string? sortBy, string direction);
    Task<Employee?> GetEmployeeById(string id);
    Task<string> CreateEmployee(Employee employee);
    Task<Employee> UpdateEmployee(Employee employee);
    Task DeleteEmployee(Employee employee);
}