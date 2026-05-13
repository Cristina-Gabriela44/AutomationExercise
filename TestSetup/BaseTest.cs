using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace AutomationExercise.TestSetup;

/// <summary>
/// Base test class that all test classes inherit from.
/// Provides shared browser setup, navigation helpers, and ad-dismissal logic.
/// </summary>
public class BaseTest : PageTest
{
    protected const string BaseUrl = "https://automationexercise.com";

    /// <summary>
    /// Navigates to the base URL and verifies the home page loaded.
    /// Also handles any consent/ad popups that may appear.
    /// </summary>
    protected async Task NavigateToHomePage()
    {
        await Page.GotoAsync(BaseUrl);
        // Wait for consent dialog / ads to load before dismissing
        await Page.WaitForTimeoutAsync(1000);
        await HandleAdsIfPresent();
        await Expect(Page).ToHaveTitleAsync(new Regex("Automation Exercise"));
    }

    /// <summary>
    /// Navigates to any page on the site and handles ads.
    /// </summary>
    protected async Task NavigateToPage(string path)
    {
        var url = path.StartsWith("http") ? path : $"{BaseUrl}/{path.TrimStart('/')}";
        await Page.GotoAsync(url);
        await HandleAdsIfPresent();
    }

    /// <summary>
    /// The site shows a GDPR cookie consent popup (fc-consent-root) and Google ads.
    /// This method dismisses both so they don't block test interactions.
    /// </summary>
    protected async Task HandleAdsIfPresent()
    {
        // Step 1: Handle the cookie consent dialog (fc-consent-root)
        try
        {
            var consentButton = Page.Locator(".fc-consent-root .fc-cta-consent, .fc-consent-root .fc-button-consent, .fc-consent-root button.fc-cta-consent");
            if (await consentButton.IsVisibleAsync())
            {
                await consentButton.ClickAsync();
                await Page.WaitForTimeoutAsync(500);
            }
        }
        catch
        {
            // No consent dialog present
        }

        // Step 2: Remove any remaining overlays and ads via JavaScript
        try
        {
            await Page.EvaluateAsync(@"() => {
                // Remove cookie consent overlay
                document.querySelectorAll('.fc-consent-root, .fc-dialog-overlay, .fc-dialog-container').forEach(el => el.remove());
                // Remove Google ad iframes
                document.querySelectorAll('iframe[id*=""google_ads""], iframe[id*=""aswift""], iframe[src*=""googleads""]').forEach(el => el.remove());
                // Remove ad overlay divs
                document.querySelectorAll('div[id*=""google_ads""], div[class*=""ad-""], ins.adsbygoogle, #ad_position_box').forEach(el => el.remove());
                // Remove any fixed/absolute positioned overlays that might block clicks
                document.querySelectorAll('[class*=""overlay""]').forEach(el => {
                    const style = window.getComputedStyle(el);
                    if (style.position === 'fixed' || style.position === 'absolute') {
                        el.remove();
                    }
                });
            }");
        }
        catch
        {
            // Ignore errors from ad removal
        }
    }

    /// <summary>
    /// Scrolls to a specific element to make sure it's visible before interacting.
    /// </summary>
    protected async Task ScrollToElement(ILocator locator)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        await Page.WaitForTimeoutAsync(300);
    }

    /// <summary>
    /// Clicks an element after handling any potential ad overlays.
    /// </summary>
    protected async Task SafeClick(ILocator locator)
    {
        await HandleAdsIfPresent();
        await locator.ScrollIntoViewIfNeededAsync();
        await locator.ClickAsync();
    }
}
