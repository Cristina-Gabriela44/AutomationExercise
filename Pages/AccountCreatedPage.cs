using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the 'Account Created' confirmation page.
/// </summary>
public class AccountCreatedPage
{
    private readonly IPage _page;

    public AccountCreatedPage(IPage page)
    {
        _page = page;
    }

    public ILocator AccountCreatedHeading => _page.Locator("[data-qa='account-created']");
    public ILocator ContinueButton => _page.Locator("[data-qa='continue-button']");

    /// <summary>
    /// Clicks the 'Continue' button after account creation.
    /// </summary>
    public async Task ClickContinue()
    {
        await ContinueButton.ClickAsync();
    }
}
