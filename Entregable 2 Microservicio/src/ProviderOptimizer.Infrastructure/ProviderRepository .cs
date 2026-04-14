using ProviderOptimizer.Application.Interfaces;
using System;
using ProviderOptimizer.Domain.Entities;    
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace ProviderOptimizer.Infrastructure
{
    public class ProviderRepository : IProviderRepository
    {
        private readonly AppDbContext _context;

        public ProviderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Provider>> GetAvailableProviders()
        {
            return await _context.Providers
                .Where(p => p.Availability)
                .ToListAsync();
        }
    }
}
