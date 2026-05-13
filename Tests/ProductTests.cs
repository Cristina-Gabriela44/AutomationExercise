using AutomationExercise.Pages;
using AutomationExercise.TestSetup;

namespace AutomationExercise.Tests;

// Teste pentru pagina de produse si functia de cautare
[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ProductTests : BaseTest
{
    // TC8 - verificam lista de produse si pagina de detalii a unui produs
    [Test]
    public async Task TC8_VerifyAllProductsAndProductDetailPage()
    {
        await NavigateToHomePage();

        // mergem la pagina de produse
        var homePage = new HomePage(Page);
        await homePage.ClickProducts();
        await HandleAdsIfPresent();

        // verificam ca suntem pe pagina corecta si lista e vizibila
        var productsPage = new ProductsPage(Page);
        await Expect(Page).ToHaveURLAsync(new Regex(".*/products"));
        await Expect(productsPage.AllProductsHeading).ToBeVisibleAsync();

        // verificam ca exista cel putin un produs
        await Expect(productsPage.ProductsList).ToBeVisibleAsync();
        var productCount = await productsPage.ProductCards.CountAsync();
        Assert.That(productCount, Is.GreaterThan(0), "Products list should contain at least one product");

        // dam click pe primul produs
        await productsPage.ClickViewFirstProduct();
        await HandleAdsIfPresent();

        // verificam ca suntem pe pagina de detalii
        await Expect(Page).ToHaveURLAsync(new Regex(".*/product_details/.*"));

        // verificam ca toate campurile sunt afisate
        await Expect(productsPage.ProductName).ToBeVisibleAsync();
        await Expect(productsPage.ProductCategory).ToBeVisibleAsync();
        await Expect(productsPage.ProductPrice).ToBeVisibleAsync();
        await Expect(productsPage.ProductAvailability).ToBeVisibleAsync();
        await Expect(productsPage.ProductCondition).ToBeVisibleAsync();
        await Expect(productsPage.ProductBrand).ToBeVisibleAsync();

        // verificam ca numele si pretul nu sunt goale
        var name = await productsPage.ProductName.TextContentAsync();
        Assert.That(name, Is.Not.Null.And.Not.Empty, "Product name should not be empty");

        var price = await productsPage.ProductPrice.TextContentAsync();
        Assert.That(price, Is.Not.Null.And.Not.Empty, "Product price should not be empty");
    }

    // TC9 - cautam un produs si verificam ca rezultatele sunt relevante
    [Test]
    public async Task TC9_SearchProduct()
    {
        await NavigateToHomePage();

        // mergem la produse
        var homePage = new HomePage(Page);
        await homePage.ClickProducts();
        await HandleAdsIfPresent();

        // verificam ca pagina s-a incarcat
        var productsPage = new ProductsPage(Page);
        await Expect(productsPage.AllProductsHeading).ToBeVisibleAsync();

        // cautam dupa termenul "Top"
        string searchTerm = "Top";
        await productsPage.SearchForProduct(searchTerm);
        await HandleAdsIfPresent();

        // trebuie sa apara heading-ul de rezultate
        await Expect(productsPage.SearchedProductsHeading).ToBeVisibleAsync();

        // trebuie sa existe cel putin un rezultat
        var searchResults = await productsPage.ProductCards.CountAsync();
        Assert.That(searchResults, Is.GreaterThan(0), $"Search for '{searchTerm}' should return at least one result");

        // verificam primele 3 rezultate sa contina termenul cautat
        for (int i = 0; i < Math.Min(searchResults, 3); i++) // Check first 3 results
        {
            var productName = await productsPage.ProductCards.Nth(i).Locator(".productinfo p").TextContentAsync();
            Assert.That(productName?.ToLower(), Does.Contain(searchTerm.ToLower()),
                $"Product '{productName}' should contain search term '{searchTerm}'");
        }
    }
}