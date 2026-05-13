using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the Cart page (https://automationexercise.com/view_cart).
/// </summary>
public class CartPage
{
    private readonly IPage _page;

    public CartPage(IPage page)
    {
        _page = page;
    }

    // --- Cart table ---
    public ILocator CartInfoTable => _page.Locator("#cart_info_table");
    public ILocator CartRows => _page.Locator("#cart_info_table tbody tr");
    public ILocator EmptyCartMessage => _page.Locator("#empty_cart");

    // --- Cart item details ---
    public ILocator CartPrices => _page.Locator("td.cart_price p");
    public ILocator CartQuantities => _page.Locator("td.cart_quantity button");
    public ILocator CartTotals => _page.Locator("td.cart_total p");
    public ILocator CartDeleteButtons => _page.Locator("td.cart_delete a");

    // --- Checkout ---
    public ILocator ProceedToCheckoutButton => _page.Locator("a:has-text('Proceed To Checkout')");
    public ILocator RegisterLoginLink => _page.Locator("a:has-text('Register / Login')");

    // --- Subscription (footer) ---
    public ILocator SubscriptionHeading => _page.Locator("h2:has-text('Subscription')");
    public ILocator SubscriptionEmailInput => _page.Locator("#susbscribe_email");
    public ILocator SubscriptionSubmitButton => _page.Locator("#subscribe");
    public ILocator SubscriptionSuccessMessage => _page.Locator("#success-subscribe .alert-success");

    /// <summary>
    /// Gets the number of products in the cart.
    /// </summary>
    public async Task<int> GetCartItemCount()
    {
        return await CartRows.CountAsync();
    }

    /// <summary>
    /// Gets the price text of a specific cart row (0-indexed).
    /// </summary>
    public async Task<string> GetItemPrice(int index)
    {
        return await CartPrices.Nth(index).TextContentAsync() ?? "";
    }

    /// <summary>
    /// Gets the quantity text of a specific cart row (0-indexed).
    /// </summary>
    public async Task<string> GetItemQuantity(int index)
    {
        return await CartQuantities.Nth(index).TextContentAsync() ?? "";
    }

    /// <summary>
    /// Gets the total price text of a specific cart row (0-indexed).
    /// </summary>
    public async Task<string> GetItemTotal(int index)
    {
        return await CartTotals.Nth(index).TextContentAsync() ?? "";
    }

    /// <summary>
    /// Clicks the delete (X) button for a specific cart row (0-indexed).
    /// </summary>
    public async Task DeleteItem(int index)
    {
        await CartDeleteButtons.Nth(index).ClickAsync();
    }

    /// <summary>
    /// Clicks 'Proceed To Checkout'.
    /// </summary>
    public async Task ClickProceedToCheckout()
    {
        await ProceedToCheckoutButton.ClickAsync();
    }
}
