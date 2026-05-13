using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the Home Page (https://automationexercise.com/).
/// Contains locators and actions for the main landing page.
/// </summary>
public class HomePage
{
    private readonly IPage _page;

    public HomePage(IPage page)
    {
        _page = page;
    }

    // --- Navigation links (scoped to header to avoid desktop+mobile duplicates) ---
    private ILocator NavBar => _page.Locator(".navbar-nav").First;
    public ILocator SignupLoginLink => NavBar.Locator("a[href='/login']");
    public ILocator LogoutLink => NavBar.Locator("a[href='/logout']");
    public ILocator DeleteAccountLink => NavBar.Locator("a[href='/delete_account']");
    public ILocator ContactUsLink => NavBar.Locator("a[href='/contact_us']");
    public ILocator ProductsLink => NavBar.Locator("a[href='/products']");
    public ILocator CartLink => NavBar.Locator("a[href='/view_cart']");
    public ILocator TestCasesLink => NavBar.Locator("a[href='/test_cases']");
    public ILocator HomeLink => NavBar.Locator("a[href='/']");
    public ILocator LoggedInAs => NavBar.Locator("a:has-text(' Logged in as ')");

    // --- Subscription section (footer) ---
    public ILocator SubscriptionHeading => _page.Locator("h2:has-text('Subscription')");
    public ILocator SubscriptionEmailInput => _page.Locator("#susbscribe_email");
    public ILocator SubscriptionSubmitButton => _page.Locator("#subscribe");
    public ILocator SubscriptionSuccessMessage => _page.Locator("#success-subscribe .alert-success");

    // --- Scroll elements ---
    public ILocator ScrollUpArrow => _page.Locator("#scrollUp");
    public ILocator CarouselHeading => _page.Locator("h2:has-text('Full-Fledged practice website for Automation Engineers')").First;

    // --- Featured items ---
    public ILocator FeaturedItems => _page.Locator(".features_items");
    public ILocator ProductCards => _page.Locator(".features_items .col-sm-4");

    // --- Category sidebar ---
    public ILocator CategorySidebar => _page.Locator(".left-sidebar");

    /// <summary>
    /// Clicks the 'Signup / Login' nav link.
    /// </summary>
    public async Task ClickSignupLogin()
    {
        await SignupLoginLink.ClickAsync();
    }

    /// <summary>
    /// Clicks the 'Logout' nav link.
    /// </summary>
    public async Task ClickLogout()
    {
        await LogoutLink.ClickAsync();
    }

    /// <summary>
    /// Clicks the 'Delete Account' nav link.
    /// </summary>
    public async Task ClickDeleteAccount()
    {
        await DeleteAccountLink.ClickAsync();
    }

    /// <summary>
    /// Clicks the 'Contact Us' nav link.
    /// </summary>
    public async Task ClickContactUs()
    {
        await ContactUsLink.ClickAsync();
    }

    /// <summary>
    /// Clicks the 'Products' nav link.
    /// </summary>
    public async Task ClickProducts()
    {
        await ProductsLink.ClickAsync();
    }

    /// <summary>
    /// Clicks the 'Cart' nav link.
    /// </summary>
    public async Task ClickCart()
    {
        await CartLink.ClickAsync();
    }

    /// <summary>
    /// Verifies the user is logged in by checking for 'Logged in as <username>'.
    /// </summary>
    public async Task<bool> IsLoggedIn()
    {
        return await LoggedInAs.IsVisibleAsync();
    }

    /// <summary>
    /// Gets the username from the 'Logged in as' text.
    /// </summary>
    public async Task<string> GetLoggedInUsername()
    {
        var text = await LoggedInAs.TextContentAsync() ?? "";
        return text.Replace("Logged in as", "").Trim();
    }

    /// <summary>
    /// Subscribes with the given email in the footer subscription form.
    /// </summary>
    public async Task SubscribeWithEmail(string email)
    {
        await SubscriptionEmailInput.ScrollIntoViewIfNeededAsync();
        await SubscriptionEmailInput.FillAsync(email);
        await SubscriptionSubmitButton.ClickAsync();
    }
}
