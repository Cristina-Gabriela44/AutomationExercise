using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the Products page (https://automationexercise.com/products)
/// and individual Product Detail pages.
/// </summary>
public class ProductsPage
{
    private readonly IPage _page;

    public ProductsPage(IPage page)
    {
        _page = page;
    }

    // --- Products list page ---
    public ILocator AllProductsHeading => _page.Locator("h2.title:has-text('All Products')");
    public ILocator SearchedProductsHeading => _page.Locator("h2.title:has-text('Searched Products')");
    public ILocator ProductsList => _page.Locator(".features_items");
    public ILocator ProductCards => _page.Locator(".features_items .col-sm-4");
    public ILocator SearchInput => _page.Locator("#search_product");
    public ILocator SearchButton => _page.Locator("#submit_search");

    // --- Product detail page ---
    public ILocator ProductName => _page.Locator(".product-information h2");
    public ILocator ProductCategory => _page.Locator(".product-information p:has-text('Category')");
    public ILocator ProductPrice => _page.Locator(".product-information span span");
    public ILocator ProductAvailability => _page.Locator(".product-information p:has-text('Availability')");
    public ILocator ProductCondition => _page.Locator(".product-information p:has-text('Condition')");
    public ILocator ProductBrand => _page.Locator(".product-information p:has-text('Brand')");

    // --- Add to cart (on products list page) ---
    public ILocator FirstProductOverlay => _page.Locator(".features_items .col-sm-4").Nth(0).Locator(".product-overlay");
    public ILocator FirstProductAddToCart => _page.Locator(".features_items .col-sm-4").Nth(0).Locator(".product-overlay .add-to-cart");
    public ILocator SecondProductOverlay => _page.Locator(".features_items .col-sm-4").Nth(1).Locator(".product-overlay");
    public ILocator SecondProductAddToCart => _page.Locator(".features_items .col-sm-4").Nth(1).Locator(".product-overlay .add-to-cart");

    // --- Modal after adding to cart ---
    public ILocator ContinueShoppingButton => _page.Locator("button:has-text('Continue Shopping')");
    public ILocator ViewCartLink => _page.Locator("a:has-text('View Cart')").First;

    /// <summary>
    /// Clicks 'View Product' for the first product in the list.
    /// </summary>
    public async Task ClickViewFirstProduct()
    {
        var viewProductLink = _page.Locator("a[href='/product_details/1']");
        await viewProductLink.ScrollIntoViewIfNeededAsync();
        await viewProductLink.ClickAsync();
    }

    /// <summary>
    /// Searches for a product by name.
    /// </summary>
    public async Task SearchForProduct(string productName)
    {
        await SearchInput.FillAsync(productName);
        await SearchButton.ClickAsync();
    }

    /// <summary>
    /// Clicks 'Add to Cart' on the first product (using always-visible button, not hover overlay).
    /// </summary>
    public async Task AddFirstProductToCart()
    {
        var firstProduct = _page.Locator(".features_items .col-sm-4").Nth(0);
        await firstProduct.ScrollIntoViewIfNeededAsync();
        // Use the always-visible add-to-cart button inside .productinfo (not the hover overlay)
        await firstProduct.Locator(".productinfo .add-to-cart").ClickAsync();
    }

    /// <summary>
    /// Clicks 'Add to Cart' on the second product (using always-visible button, not hover overlay).
    /// </summary>
    public async Task AddSecondProductToCart()
    {
        var secondProduct = _page.Locator(".features_items .col-sm-4").Nth(1);
        await secondProduct.ScrollIntoViewIfNeededAsync();
        // Use the always-visible add-to-cart button inside .productinfo (not the hover overlay)
        await secondProduct.Locator(".productinfo .add-to-cart").ClickAsync();
    }

    /// <summary>
    /// Clicks 'Continue Shopping' in the modal that appears after adding to cart.
    /// </summary>
    public async Task ClickContinueShopping()
    {
        var button = _page.Locator("button.close-modal, button:has-text('Continue Shopping')").First;
        await button.ClickAsync();
    }

    /// <summary>
    /// Clicks 'View Cart' in the modal that appears after adding to cart.
    /// </summary>
    public async Task ClickViewCart()
    {
        var link = _page.Locator("#cartModal a[href='/view_cart'], .modal-body a[href='/view_cart']").First;
        await link.ClickAsync();
    }
}
