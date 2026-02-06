using FacilitiesApi.Models;

namespace FacilitiesApi.Repositories;

public interface ILenderRepository
{
    Task<Lender?> GetLender(int id);
    Task<List<Lender>> GetAllLenders();
    Task AddLender(Lender lender);
}