using FluentValidation;
using RealStateManagement.Application.Dto.Property;
using RealStateManagement.Domain.Entities.Common.Enums;

namespace RealStateManagement.Application.Validators
{
    class PropertyRequestValidator : AbstractValidator<GetAllPropertiesRequest>
    {
        public PropertyRequestValidator()
        {
            RuleFor(x => x.Type)
            .Must(value => Enum.TryParse<PropertyType>(value, true, out _))
            .WithMessage("Type must be either 'Rent' or 'Sale'.");

            RuleFor(x => x.PageSize)
                .GreaterThanOrEqualTo(1)
                .LessThanOrEqualTo(25);

            RuleFor(x => x.PageSize)
                .GreaterThanOrEqualTo(1);
        }
    }
}
