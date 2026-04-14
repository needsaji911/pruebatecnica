using FluentValidation;
using ProviderOptimizer.Application.DTOs;

public class OptimizeRequestValidator : AbstractValidator<OptimizeRequestDTO>
{
    public OptimizeRequestValidator()
    {
        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90)
            .WithMessage("Latitud inválida");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180)
            .WithMessage("Longitud inválida");
    }
}