using FluentValidation;

namespace Restaurants.Application.Dishes.Commands.CreateDish
{
    public class CreateDishCommandValidator:AbstractValidator<CreateDishCommand>
    {
        public CreateDishCommandValidator()
        {
            RuleFor(X => X.Price)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Price Must be Non-Negative Number");

            RuleFor(X => X.KiloCalories)
               .GreaterThanOrEqualTo(0)
               .WithMessage("KiloCalories Must be Non-Negative Number");
        }
    }
}
