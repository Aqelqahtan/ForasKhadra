using ForasKhadra.API.Models;

namespace ForasKhadra.API.Services
{
    public interface IOpportunityService
    {
        Task<IEnumerable<Opportunity>> GetAllAsync(string? searchTerm, string? type, string? country, bool? isFullyFunded, int pageNumber, int pageSize);
        Task<Opportunity?> GetByIdAsync(int id);
        Task<Opportunity> CreateAsync(Opportunity opportunity);
        Task<bool> UpdateAsync(int id, Opportunity opportunity);
        Task<bool> DeleteAsync(int id);
    }
}