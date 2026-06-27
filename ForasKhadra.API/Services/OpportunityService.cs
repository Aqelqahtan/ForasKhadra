using ForasKhadra.API.Interfaces;
using ForasKhadra.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ForasKhadra.API.Services
{
    public class OpportunityService : IOpportunityService
    {
        private readonly IOpportunityRepository _repository;

        public OpportunityService(IOpportunityRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Opportunity>> GetAllAsync(string? searchTerm, string? type, string? country, bool? isFullyFunded, int pageNumber, int pageSize)
        {
            var query = _repository.GetAll();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(o => o.Title.Contains(searchTerm) || o.Description.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(type))
                query = query.Where(o => o.Type == type);

            if (!string.IsNullOrWhiteSpace(country))
                query = query.Where(o => o.Country == country);

            if (isFullyFunded.HasValue)
                query = query.Where(o => o.IsFullyFunded == isFullyFunded.Value);

            var skipResults = (pageNumber - 1) * pageSize;

            return await query.Skip(skipResults).Take(pageSize).ToListAsync();
        }

        public async Task<Opportunity?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Opportunity> CreateAsync(Opportunity opportunity)
        {
            opportunity.CreatedAt = DateTime.UtcNow;
            await _repository.AddAsync(opportunity);
            await _repository.SaveChangesAsync();
            return opportunity;
        }

        public async Task<bool> UpdateAsync(int id, Opportunity updatedOpportunity)
        {
            var existingOpportunity = await _repository.GetByIdAsync(id);
            if (existingOpportunity == null) return false;

            existingOpportunity.Title = updatedOpportunity.Title;
            existingOpportunity.Description = updatedOpportunity.Description;
            existingOpportunity.Type = updatedOpportunity.Type;
            existingOpportunity.Country = updatedOpportunity.Country;
            existingOpportunity.Deadline = updatedOpportunity.Deadline;
            existingOpportunity.IsFullyFunded = updatedOpportunity.IsFullyFunded;

            await _repository.UpdateAsync(existingOpportunity);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var opportunity = await _repository.GetByIdAsync(id);
            if (opportunity == null) return false;

            await _repository.DeleteAsync(opportunity);
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}