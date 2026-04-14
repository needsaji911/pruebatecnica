using ProviderOptimizer.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProviderOptimizer.Domain.Services
{
    public class OptimizationService
    {
        public Provider SelectBestProvider(List<Provider> providers, Location userLocation)
        {
            return providers
                .Where(p => p.IsAvailable())
                .OrderByDescending(p => CalculateScore(p, userLocation))
                .FirstOrDefault();
        }

        private double CalculateScore(Provider provider, Location userLocation)
        {
            var distance = Math.Sqrt(
                Math.Pow(provider.Location.Latitude - userLocation.Latitude, 2) +
                Math.Pow(provider.Location.Longitude - userLocation.Longitude, 2)
            );

            return provider.Rating - distance;
        }
    }
}

