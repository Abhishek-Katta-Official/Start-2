namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceOptionLists
{
    public static readonly IReadOnlyList<string> MaritalStatuses = ["NeverMarried", "Divorced", "Widowed", "Separated", "AwaitingDivorce"];
    public static readonly IReadOnlyList<string> ChildrenStatuses = ["NoChildren", "ChildrenLivingTogether", "ChildrenNotLivingTogether", "NoPreference"];
    public static readonly IReadOnlyList<string> Genders = ["Female", "Male"];
    public static readonly IReadOnlyList<string> MotherTongues = ["Telugu", "Kannada", "Tamil", "Hindi", "Marathi", "Malayalam", "English", "Urdu", "Bengali", "Gujarati"];
    public static readonly IReadOnlyList<string> Religions = ["Hindu", "Muslim", "Christian", "Sikh", "Jain", "Buddhist", "Parsi", "Jewish", "NoReligion"];
    public static readonly IReadOnlyList<string> ReligiousPractices = ["VeryReligious", "Religious", "Moderate", "NotReligious"];
    public static readonly IReadOnlyList<string> EducationLevels = ["HighSchool", "Diploma", "Bachelors", "Masters", "Doctorate", "Professional"];
    public static readonly IReadOnlyList<string> Qualifications = ["B.Tech", "M.Tech", "MBA", "MBBS", "B.Com", "CA", "M.Sc", "PhD", "B.Sc", "BA", "MA", "LLB"];
    public static readonly IReadOnlyList<string> UniversityTypes = ["Government", "Private", "Deemed", "Foreign", "NoPreference"];
    public static readonly IReadOnlyList<string> EmploymentTypes = ["Private", "Government", "Business", "SelfEmployed", "NotWorking"];
    public static readonly IReadOnlyList<string> JobLevels = ["Entry", "Mid", "Senior", "Executive"];
    public static readonly IReadOnlyList<string> Currencies = ["INR", "USD", "GBP", "EUR", "AED", "CAD", "AUD", "SGD"];
    public static readonly IReadOnlyList<string> Countries = ["India", "United States", "United Kingdom", "Canada", "Australia", "United Arab Emirates", "Singapore", "Germany"];
    public static readonly IReadOnlyList<string> States = ["Telangana", "Andhra Pradesh", "Karnataka", "Tamil Nadu", "Maharashtra", "Kerala", "Delhi"];
    public static readonly IReadOnlyList<string> Cities = ["Hyderabad", "Bengaluru", "Karimnagar", "Warangal", "Vijayawada", "Chennai", "Pune", "Mumbai"];
    public static readonly IReadOnlyList<string> Diets = ["Vegetarian", "NonVegetarian", "Eggetarian", "Vegan", "Jain"];
    public static readonly IReadOnlyList<string> Habits = ["Never", "Occasionally", "Regularly"];
    public static readonly IReadOnlyList<string> FitnessLevels = ["Active", "Moderate", "Relaxed"];
    public static readonly IReadOnlyList<string> FamilyTypes = ["Nuclear", "Joint", "Extended"];
    public static readonly IReadOnlyList<string> FamilyStatuses = ["MiddleClass", "UpperMiddleClass", "Rich", "Affluent"];
    public static readonly IReadOnlyList<string> FamilyValues = ["Traditional", "Moderate", "Liberal"];
    public static readonly IReadOnlyList<string> ManglikStatuses = ["Yes", "No", "Partial", "Unknown"];
    public static readonly IReadOnlyList<string> Rashis = ["Mesha", "Vrishabha", "Mithuna", "Karka", "Simha", "Kanya", "Tula", "Vrischika", "Dhanu", "Makara", "Kumbha", "Meena"];
    public static readonly IReadOnlyList<string> Nakshatras =
    [
        "Ashwini", "Bharani", "Krittika", "Rohini", "Mrigashira", "Ardra", "Punarvasu", "Pushya", "Ashlesha",
        "Magha", "Purva Phalguni", "Uttara Phalguni", "Hasta", "Chitra", "Swati", "Vishakha", "Anuradha", "Jyeshtha",
        "Mula", "Purva Ashadha", "Uttara Ashadha", "Shravana", "Dhanishta", "Shatabhisha", "Purva Bhadrapada", "Uttara Bhadrapada", "Revati",
    ];
}
