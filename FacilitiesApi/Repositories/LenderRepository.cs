using FacilitiesApi.Data;
using FacilitiesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FacilitiesApi.Repositories;

public class LenderRepository : ILenderRepository
{
    private readonly AppDbContext _context;

    public LenderRepository(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<Lender?> GetLender(int id)
    {
        return await _context.Lenders
            .Include(lender => lender.Facilities)
            .FirstOrDefaultAsync(lender => lender.Id == id);
    }

    public async Task<List<Lender>> GetAllLenders()
    {
        return await _context.Lenders
            .Include(lender => lender.Facilities)
            .ToListAsync();
    }
    
    public async Task AddLender(Lender lender)
    {
        await _context.Lenders.AddAsync(lender);
        
        await _context.SaveChangesAsync();
    }
}