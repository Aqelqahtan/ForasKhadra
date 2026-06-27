using ForasKhadra.API.Models;

namespace ForasKhadra.API.Interfaces
{
    public interface IOpportunityRepository
    {
        IQueryable<Opportunity> GetAll();
        Task<Opportunity?> GetByIdAsync(int id);
        Task AddAsync(Opportunity opportunity);
        Task UpdateAsync(Opportunity opportunity);
        Task DeleteAsync(Opportunity opportunity);
        Task SaveChangesAsync();
    }
}