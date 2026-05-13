using Microsoft.Playwright;
using AutomationExercise.TestSetup;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the Account Registration form that appears after clicking Signup.
/// This is the full registration form with title, password, date of birth, address, etc.
/// </summary>
public class SignupFormPage
{
    private readonly IPage _page;

    public SignupFormPage(IPage page)
    {
        _page = page;
    }

    // --- Account Information section ---
    public ILocator EnterAccountInfoHeading => _page.Locator("h2 b:has-text('Enter Account Information')");
    public ILocator TitleMr => _page.Locator("#id_gender1");
    public ILocator TitleMrs => _page.Locator("#id_gender2");
    public ILocator PasswordInput => _page.Locator("[data-qa='password']");
    public ILocator DayDropdown => _page.Locator("[data-qa='days']");
    public ILocator MonthDropdown => _page.Locator("[data-qa='months']");
    public ILocator YearDropdown => _page.Locator("[data-qa='years']");
    public ILocator NewsletterCheckbox => _page.Locator("#newsletter");
    public ILocator SpecialOffersCheckbox => _page.Locator("#optin");

    // --- Address Information section ---
    public ILocator FirstNameInput => _page.Locator("[data-qa='first_name']");
    public ILocator LastNameInput => _page.Locator("[data-qa='last_name']");
    public ILocator CompanyInput => _page.Locator("[data-qa='company']");
    public ILocator Address1Input => _page.Locator("[data-qa='address']");
    public ILocator Address2Input => _page.Locator("[data-qa='address2']");
    public ILocator CountryDropdown => _page.Locator("[data-qa='country']");
    public ILocator StateInput => _page.Locator("[data-qa='state']");
    public ILocator CityInput => _page.Locator("[data-qa='city']");
    public ILocator ZipcodeInput => _page.Locator("[data-qa='zipcode']");
    public ILocator MobileNumberInput => _page.Locator("[data-qa='mobile_number']");
    public ILocator CreateAccountButton => _page.Locator("[data-qa='create-account']");

    /// <summary>
    /// Fills in the complete registration form using the provided data and submits it.
    /// </summary>
    public async Task FillRegistrationForm(RegistrationData data)
    {
        // Select title
        await TitleMr.CheckAsync();

        // Account info
        await PasswordInput.FillAsync(data.Password);
        await DayDropdown.SelectOptionAsync("15");
        await MonthDropdown.SelectOptionAsync("6");
        await YearDropdown.SelectOptionAsync("1995");

        // Checkboxes
        await NewsletterCheckbox.CheckAsync();
        await SpecialOffersCheckbox.CheckAsync();

        // Address info
        await FirstNameInput.FillAsync(data.FirstName);
        await LastNameInput.FillAsync(data.LastName);
        await CompanyInput.FillAsync(data.Company);
        await Address1Input.FillAsync(data.Address1);
        await Address2Input.FillAsync(data.Address2);
        await CountryDropdown.SelectOptionAsync(data.Country);
        await StateInput.FillAsync(data.State);
        await CityInput.FillAsync(data.City);
        await ZipcodeInput.FillAsync(data.Zipcode);
        await MobileNumberInput.FillAsync(data.MobileNumber);

        // Submit
        await CreateAccountButton.ClickAsync();
    }
}
