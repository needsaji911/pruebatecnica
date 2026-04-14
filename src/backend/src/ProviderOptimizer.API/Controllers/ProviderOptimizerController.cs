using Microsoft.AspNetCore.Mvc;
using ProviderOptimizer.Application.DTOs;
using ProviderOptimizer.Application.Interfaces;
using ProviderOptimizer.Application.UseCases;

namespace ProviderOptimizer.API.Controllers
{
    [ApiController]
    [Route("api/v1/provider-optimizer")]
    public class ProviderOptimizerController : ControllerBase
    {
        private readonly OptimizeProviderUseCase _useCase;
        private readonly IProviderRepository _repository;
        private readonly ILogger<ProviderOptimizerController> _logger;

        public ProviderOptimizerController(
            OptimizeProviderUseCase useCase,
            IProviderRepository repository,
            ILogger<ProviderOptimizerController> logger)
        {
            _useCase = useCase;
            _repository = repository;
            _logger = logger;
        }

       
        [HttpPost("optimize")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Optimize([FromBody] OptimizeRequestDTO request)
        {
            _logger.LogInformation("Iniciando optimización de proveedor");

            var result = await _useCase.Execute(request);

            return Ok(result);
        }

      
        [HttpGet("providers/available")]
        public async Task<IActionResult> GetAvailableProviders()
        {
            var providers = await _repository.GetAvailableProviders();
            return Ok(providers);
        }
    }
}  