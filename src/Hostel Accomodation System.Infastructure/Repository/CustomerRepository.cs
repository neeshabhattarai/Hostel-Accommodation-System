using System.Linq.Expressions;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure.Persistency;
using Microsoft.EntityFrameworkCore;

namespace Hostel_Accomodation_System.Infastructure.Repository;

public class CustomerRepository(HostelDb context):ICustomer
{
    public async Task<(List<Customer> customers, int count)> GetAllCustomer(int pageNumber, int pageSize, string? search, string? sortBy, string direction)
    {
        IQueryable<Customer> customers = context.Customers.Include(x => x.Rooms)
            .Include(x => x.Transactions)
            .Where(x => x.FirstName == search || search == null || x.PhoneNumber.Contains(search) ||
                        x.Address.Contains(search));
        var orderTitle=new Dictionary<string,Expression<Func<Customer, object>>>
        {
            {nameof(Domain.Entities.Customer.Id),x=>x.Id},
            {nameof(Domain.Entities.Customer.FirstName),x=>x.FirstName},
            {nameof(Domain.Entities.Customer.LastName),x=>x.LastName},
            {nameof(Domain.Entities.Customer.PhoneNumber),x=>x.PhoneNumber},
            {nameof(Domain.Entities.Customer.Email),x=>x.Email},
            {nameof(Domain.Entities.Customer.UserName),x=>x.UserName},
        };
        var orderBy = String.IsNullOrEmpty(sortBy) ? "Id" : sortBy;
        customers=SortDirection.Desc.ToLower()==direction?customers.OrderByDescending(orderTitle[orderBy]) 
            : customers.OrderBy(orderTitle[orderBy]);
        customers.Skip((pageNumber - 1) * pageSize).Take(pageSize);
        return (customers.ToList(), customers.Count());
    }

    public async Task<Customer?> GetCustomerById(string id)
    {
        var customer=await context.Customers.FirstOrDefaultAsync(x => x.Id == id);
        if(customer==null)
            return null;
        return customer;
    }

    public async Task<string> AddCustomer(Customer customer)
    {
        await context.Customers.AddAsync(customer);
       await context.SaveChangesAsync();
        return customer.Id;
    }

    public async Task<Customer?> UpdateCustomer(Customer customer)
    {
        var customerInDb=await GetCustomerById(customer.Id);
        customerInDb.FirstName = customer.FirstName;
        customerInDb.LastName = customer.LastName;
        customerInDb.PhoneNumber = customer.PhoneNumber;
        customerInDb.Email = customer.Email;
        customerInDb.UserName = customer.UserName;
        context.Customers.Update(customerInDb);
        await context.SaveChangesAsync();
        return customer;
    }


    public async Task DeleteCustomer(Customer customer)
    { 
        context.Customers.Remove(customer);
        await context.SaveChangesAsync();
    }
}