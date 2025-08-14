using Application.Common.Constants;
using Application.Common.Validator;
using Application.Features.CarsFeature.Commands;
using FluentValidation;

namespace Application.Features.CarsFeature.Validators
{
    public class UpdateCarCommandValidator : ValidatorBase<UpdateCarCommand>
    {
        public UpdateCarCommandValidator()
        {
            RuleFor(v => v.Brand).NotEmpty()
                .WithMessage(ValidationConstants.FirstNameMustHasValue);
            RuleFor(v => v.Model).NotEmpty()
               .WithMessage(ValidationConstants.ModelMustHaveValue);

            RuleFor(v => v.Description).NotEmpty()
                .WithMessage(ValidationConstants.DescriptionMustHaveValue);

            RuleFor(v => v.Year).NotEmpty()
                .WithMessage(ValidationConstants.YearMustHaveValue)
                .GreaterThan(1900)
                .WithMessage(ValidationConstants.YearMustBeValid)
                .LessThanOrEqualTo(DateTime.Now.Year + 1)
                .WithMessage(ValidationConstants.YearCannotBeFuture);

            RuleFor(v => v.Price).NotEmpty()
                .WithMessage(ValidationConstants.PriceMustHaveValue)
                .GreaterThan(0)
                .WithMessage(ValidationConstants.PriceMustBePositive);

            RuleFor(v => v.Stock).NotEmpty()
                .WithMessage(ValidationConstants.StockMustHaveValue)
                .GreaterThanOrEqualTo(0)
                .WithMessage(ValidationConstants.StockMustBeNonNegative);

            RuleFor(v => v.Color).NotEmpty()
                .WithMessage(ValidationConstants.ColorMustHaveValue);

            RuleFor(v => v.Image).NotEmpty()
                .WithMessage(ValidationConstants.ImageMustHaveValue);

            RuleFor(v => v.Gallery).NotEmpty()
                .WithMessage(ValidationConstants.GalleryMustHaveValue);

        }
    }
}
