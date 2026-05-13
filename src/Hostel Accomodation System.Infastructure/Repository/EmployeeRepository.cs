using System.Linq.Expressions;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure.Persistency;
using Microsoft.EntityFrameworkCore;

namespace Hostel_Accomodation_System.Infastructure.Repository;

public class EmployeeRepository(HostelDb context):IEmployee
{
    public async Task<(List<Employee>,int)> GetAllEmployee(int pageNumber, int pageSize, string? search, string? sortBy, string direction)
    {
        IQueryable<Employee> result = context.Employees.Include(x => x.Hostel).Include(x => x.Transactions)
            .Where(x => x.Hostel.Name.Contains(search) || x.Address.Contains(search) ||
                        x.PhoneNumber.Contains(search) || search == null || x.LastName.Contains(search) ||
                        x.FirstName.Contains(search) || x.FirstName.Contains(search));
            
            var orderTitle=new Dictionary<string,Expression<Func<Employee,object>>>
            {
                {nameof(Employee.Id),x => x.Id},
                 {nameof(Employee.FirstName),x=>x.FirstName},
                 {nameof(Employee.LastName),x=>x.LastName},
                 {nameof(Employee.PhoneNumber),x=>x.PhoneNumber},
                 {nameof(Employee.UserName),x=>x.UserName},
                 {nameof(Employee.Hostel.Name),x=>x.Hostel.Name}
            };
            var orderBy=sortBy==null?orderTitle["Id"]:orderTitle[sortBy];
           result= SortDirection.Desc.ToLower() == direction
                ? result.OrderByDescending(orderBy)
                : result.OrderBy(orderBy);
           result.Skip((pageNumber - 1) * pageSize).Take(pageSize);
           return (result.ToList(),result.Count());
    }

    public async Task<Employee?> GetEmployeeById(string id)
    {
       var result=await context.Employees.Include(x => x.Hostel).
            Include(x => x.Transactions).FirstOrDefaultAsync(x => x.Id == id);
       if(result==null)
           return null;
       return result;

    }

    public async Task<string> CreateEmployee(Employee employee)
    {
      await context.Employees.AddAsync(employee);
      await context.SaveChangesAsync();
      return employee.Id;
      
    }

    public async Task<Employee> UpdateEmployee(Employee employee)
    { 
        var employeeInDb=await GetEmployeeById(employee.Id);
        employeeInDb.HostelId = employee.HostelId;
        employeeInDb.FirstName = employee.FirstName;
        employeeInDb.LastName = employee.LastName;
        employeeInDb.PhoneNumber = employee.PhoneNumber;
        employeeInDb.UserName = employee.UserName;
        context.Employees.Update(employee);
       await context.SaveChangesAsync();
       return employee;
    }

    public async Task DeleteEmployee(Employee employee)
    {
        context.Employees.Remove(employee);
        await context.SaveChangesAsync();
        return;
    }
}