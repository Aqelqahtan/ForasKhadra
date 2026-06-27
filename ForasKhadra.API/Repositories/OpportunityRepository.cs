using ForasKhadra.API.Data;
using ForasKhadra.API.Interfaces;
using ForasKhadra.API.Models;

namespace ForasKhadra.API.Repositories
{
    public class OpportunityRepository : IOpportunityRepository
    {
        private readonly AppDbContext _context;

        public OpportunityRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<Opportunity> GetAll()
        {
            return _context.Opportunities.AsQueryable();
        }

        public async Task<Opportunity?> GetByIdAsync(int id)
        {
            return await _context.Opportunities.FindAsync(id);
        }

        public async Task AddAsync(Opportunity opportunity)
        {
            await _context.Opportunities.AddAsync(opportunity);
        }

        public Task UpdateAsync(Opportunity opportunity)
        {
            _context.Opportunities.Update(opportunity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Opportunity opportunity)
        {
            _context.Opportunities.Remove(opportunity);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}