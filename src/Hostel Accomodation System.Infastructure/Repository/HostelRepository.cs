using System.Linq.Expressions;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure.Persistency;
using Microsoft.EntityFrameworkCore;

namespace Hostel_Accomodation_System.Infastructure.Repository;

public class HostelRepository:IHostel
{
    private readonly HostelDb _context;

    public HostelRepository(HostelDb context)
    {
        _context = context;
    }
    public (List<Hostel>, int count) GetAllHostels(string? search, int pageNumber, int pageSize,string? orderBy,string direction)
    {
        // IQueryable<Hostel> hostel=_context.Hostels.Where(x=>x.Name==search || x.Address==search || search==null);
        IQueryable<Hostel> hostel = _context.Hostels.Include(x => x.Employees).Include(y => y.Rooms).Where(x => search==null ||x.Name == search);
        var orderTitle=new Dictionary<string,Expression<Func<Hostel, object>>>
        {
            {nameof(Hostel.Name),x=>x.Name},
            {nameof(Hostel.Address),x=>x.Address}
        };
        var sortBy=orderBy==null?"Name":orderBy;
        if (orderBy!=null && !orderTitle.ContainsKey(sortBy))
        {
            throw new ArgumentException($"{nameof(orderBy)} does not exist");
        }
        hostel=direction=="desc"?hostel.OrderByDescending(orderTitle[sortBy]):hostel.OrderBy(orderTitle[sortBy]);
        hostel.Skip((pageNumber - 1) * pageSize).Take(pageSize);
        var count=hostel.Count();
        return (hostel.ToList(),count);
    }

    public async Task<Hostel> GetHostelById(string id)
    {
        var hostel = await _context.Hostels.FirstOrDefaultAsync(x => x.HostelId == id);
        if (hostel == null)
        {
            return null;
        }
        return hostel;
    }

    public async Task<Hostel> AddHostel(Hostel hostel)
    {
       await _context.Hostels.AddAsync(hostel);
       await _context.SaveChangesAsync();
       return hostel;
    }

    public async Task<Hostel?> UpdateHostel(Hostel hostel)
    {
        var hostelData=await GetHostelById(hostel.HostelId);
        if (hostelData == null)
        {
            return null;
        }
        hostelData.Name = hostel.Name;
        hostelData.PhoneNumber = hostel.PhoneNumber;
        hostelData.Address = hostel.Address;
        _context.Hostels.Update(hostelData);
        await _context.SaveChangesAsync();
        return hostel;
    }

    public async Task DeleteHostel(Hostel hostel)
    { 
        _context.Hostels.Remove(hostel);
        await _context.SaveChangesAsync();
        return; 
    }
}