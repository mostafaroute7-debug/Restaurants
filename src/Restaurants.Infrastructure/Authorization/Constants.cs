namespace Restaurants.Infrastructure.Authorization
{
    public static class PolicyNames
    {
        public const string HasNationality = "HasNationality";  
        public const string AtLeast20 = "AtLeast20";  
        public const string CreatesAtLeast2Restaurants = "CreatesAtLeast2Restaurants";  
    }
    public static class AddCliamTypes
    {
        public const string Nationality = "Nationality";
        public const string DateOfBirth = "DateOfBirth";
    }
}
