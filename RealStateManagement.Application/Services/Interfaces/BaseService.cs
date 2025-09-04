using ErrorOr;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public abstract class BaseService
{
    private readonly IServiceProvider _serviceProvider;
    protected readonly ILogger _logger;

    protected BaseService(IServiceProvider serviceProvider, ILogger logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected async Task<ErrorOr<bool>> ValidateAsync<T>(T dto)
    {
        var validator = _serviceProvider.GetService<IValidator<T>>();
        if (validator is null)
        {
            _logger.LogWarning("No validator found for {Type}", typeof(T).Name);
            return true;
        }

        ValidationResult result = await validator.ValidateAsync(dto);

        if (!result.IsValid)
        {
            _logger.LogError("Validation failed for {Type}: {Errors}",
                             typeof(T).Name,
                             string.Join(", ", result.Errors.Select(e => e.ErrorMessage)));

            var errors = result.Errors
             .ConvertAll(error => Error.Validation(
                 code: error.PropertyName,
                 description: error.ErrorMessage));

            return errors;
        }

        _logger.LogInformation("Validation passed for {Type}", typeof(T).Name);

        return true;
    }
}
