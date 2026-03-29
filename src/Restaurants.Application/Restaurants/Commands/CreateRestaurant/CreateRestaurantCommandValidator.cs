using FluentValidation;
namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant
{
    public class CreateRestaurantCommandValidator :AbstractValidator<CreateRestaurantCommand>
    {
        private readonly List<string> validCategories = ["Italian", "Mexican", "Japanese", "American", "Indian"];
        public CreateRestaurantCommandValidator()
        {
            RuleFor(dto => dto.Name)
                .Length(3, 100);

            RuleFor(dto => dto.Category)
                .Must(category => validCategories.Contains(category))
                .WithMessage("Invalid Category, Please Choose From the valid categories.");
                //.Custom((Value, Context) =>
                //{
                //    var IsValidCategory = validCategories.Contains(Value);
                //    if (!IsValidCategory)
                //    {
                //        Context.AddFailure("Category", "Invalid Category, Please Choose From the valid categories.");
                //    }
                //});

            RuleFor(dto => dto.ContactEmail)
                .EmailAddress()
                .WithMessage("Please Provide a Valid Email Address");

            RuleFor(dto => dto.PostalCode)
              .Matches(@"^\d{2}-\d{3}$")
              .WithMessage("Please Provide a valid Postal Code (XX-XXX).");
        }
    }
}
