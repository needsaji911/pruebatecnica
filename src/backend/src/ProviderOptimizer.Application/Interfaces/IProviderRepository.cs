using System;
using System.Collections.Generic;
using ProviderOptimizer.Domain.Entities;
using System.Text;

namespace ProviderOptimizer.Application.Interfaces
{
    public interface IProviderRepository
    {
        Task<List<Provider>> GetAvailableProviders();
    }

}
