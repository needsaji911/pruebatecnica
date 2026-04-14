using ProviderOptimizer.Application.DTOs;
using ProviderOptimizer.Application.Interfaces;
using ProviderOptimizer.Domain.Services;
using ProviderOptimizer.Domain.Entities;

namespace ProviderOptimizer.Application.UseCases
{
    public class OptimizeProviderUseCase
    {
        private readonly IProviderRepository _repository;
        private readonly OptimizationService _service;

        public OptimizeProviderUseCase(IProviderRepository repository)
        {
            _repository = repository;
            _service = new OptimizationService();
        }

        public async Task<OptimizationResultDTO> Execute(OptimizeRequestDTO request)
        {
            var providers = await _repository.GetAvailableProviders();

            var best = _service.SelectBestProvider(
                providers,
                new Location { Latitude = request.Latitude, Longitude = request.Longitude }
            );

            return new OptimizationResultDTO
            {
                ProviderId = best.Id,
                Name = best.Name
            };
        }
    }
}
