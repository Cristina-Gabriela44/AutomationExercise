namespace AutomationExercise.TestSetup;

/// <summary>
/// Generates unique random test data so each test run doesn't collide with previous ones.
/// </summary>
public static class TestDataHelper
{
    private static readonly Random _random = new();

    /// <summary>
    /// Generates a unique email address using a timestamp + random suffix.
    /// </summary>
    public static string GenerateEmail()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var suffix = _random.Next(1000, 9999);
        return $"testuser_{timestamp}_{suffix}@testmail.com";
    }

    /// <summary>
    /// Generates a random user name.
    /// </summary>
    public static string GenerateName()
    {
        var names = new[] { "TestUser", "AutoTest", "QAUser", "JohnDoe", "JaneSmith" };
        var suffix = _random.Next(100, 999);
        return $"{names[_random.Next(names.Length)]}_{suffix}";
    }

    /// <summary>
    /// Returns a default password for test accounts.
    /// </summary>
    public static string DefaultPassword => "TestPassword123!";

    /// <summary>
    /// Returns default registration details.
    /// </summary>
    public static RegistrationData GetRegistrationData()
    {
        return new RegistrationData
        {
            Name = GenerateName(),
            Email = GenerateEmail(),
            Password = DefaultPassword,
            FirstName = "Test",
            LastName = "User",
            Company = "QA Corp",
            Address1 = "123 Test Street",
            Address2 = "Suite 456",
            Country = "United States",
            State = "California",
            City = "Los Angeles",
            Zipcode = "90001",
            MobileNumber = "1234567890"
        };
    }
}

/// <summary>
/// Data class holding all fields needed for user registration.
/// </summary>
public class RegistrationData
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Company { get; set; } = "";
    public string Address1 { get; set; } = "";
    public string Address2 { get; set; } = "";
    public string Country { get; set; } = "";
    public string State { get; set; } = "";
    public string City { get; set; } = "";
    public string Zipcode { get; set; } = "";
    public string MobileNumber { get; set; } = "";
}
