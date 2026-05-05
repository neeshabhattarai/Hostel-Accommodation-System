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
    public Task<List<Hostel>> GetAllHostels()
    {
        var hostel = _context.Hostels.Include(x => x.Employees).Include(y => y.Rooms);
        return hostel.ToListAsync();
    }

    public async Task<Hostel> GetHostel(string id)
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

    public async Task<Hostel> UpdateHostel(Hostel hostel)
    {
        var hostelData=await _context.Hostels.FirstOrDefaultAsync(x => x.HostelId == hostel.HostelId);
        hostelData.Name = hostel.Name;
        hostelData.PhoneNumber = hostel.PhoneNumber;
        hostelData.Address = hostel.Address;
        _context.Hostels.Update(hostelData);
        await _context.SaveChangesAsync();
        return hostel;
    }

    public async Task<Hostel> DeleteHostel(Hostel hostel)
    { 
        _context.Hostels.Remove(hostel);
        await _context.SaveChangesAsync();
        return hostel;
    }
}