using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the 'Account Deleted' confirmation page.
/// </summary>
public class AccountDeletedPage
{
    private readonly IPage _page;

    public AccountDeletedPage(IPage page)
    {
        _page = page;
    }

    public ILocator AccountDeletedHeading => _page.Locator("[data-qa='account-deleted']");
    public ILocator ContinueButton => _page.Locator("[data-qa='continue-button']");

    /// <summary>
    /// Clicks the 'Continue' button after account deletion.
    /// </summary>
    public async Task ClickContinue()
    {
        await ContinueButton.ClickAsync();
    }
}
