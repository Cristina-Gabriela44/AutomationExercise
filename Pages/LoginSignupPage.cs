using Microsoft.Playwright;
using AutomationExercise.TestSetup;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the Login / Signup page (https://automationexercise.com/login).
/// Handles both the Login form and the New User Signup form.
/// </summary>
public class LoginSignupPage
{
    private readonly IPage _page;

    public LoginSignupPage(IPage page)
    {
        _page = page;
    }

    // --- Signup form ---
    public ILocator NewUserSignupHeading => _page.Locator("h2:has-text('New User Signup!')");
    public ILocator SignupNameInput => _page.Locator("[data-qa='signup-name']");
    public ILocator SignupEmailInput => _page.Locator("[data-qa='signup-email']");
    public ILocator SignupButton => _page.Locator("[data-qa='signup-button']");
    public ILocator SignupErrorMessage => _page.Locator("p:has-text('Email Address already exist!')");

    // --- Login form ---
    public ILocator LoginHeading => _page.Locator("h2:has-text('Login to your account')");
    public ILocator LoginEmailInput => _page.Locator("[data-qa='login-email']");
    public ILocator LoginPasswordInput => _page.Locator("[data-qa='login-password']");
    public ILocator LoginButton => _page.Locator("[data-qa='login-button']");
    public ILocator LoginErrorMessage => _page.Locator("p:has-text('Your email or password is incorrect!')");

    /// <summary>
    /// Fills in the signup form and clicks the Signup button.
    /// </summary>
    public async Task EnterSignupDetails(string name, string email)
    {
        await SignupNameInput.FillAsync(name);
        await SignupEmailInput.FillAsync(email);
        await SignupButton.ClickAsync();
    }

    /// <summary>
    /// Fills in the login form and clicks the Login button.
    /// </summary>
    public async Task EnterLoginDetails(string email, string password)
    {
        await LoginEmailInput.FillAsync(email);
        await LoginPasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }
}
