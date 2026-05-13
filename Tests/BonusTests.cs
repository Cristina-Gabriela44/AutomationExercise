using AutomationExercise.Pages;
using AutomationExercise.TestSetup;

namespace AutomationExercise.Tests;

// Teste bonus - scenarii suplimentare pe care le-am considerat utile
[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class BonusTests : BaseTest
{
    // verificam ca un cos gol afiseaza mesajul corespunzator
    [Test]
    public async Task TCCustom1_VerifyEmptyCartMessage()
    {
        await NavigateToHomePage();

        var homePage = new HomePage(Page);
        await homePage.ClickCart();
        await HandleAdsIfPresent();

        // verificam ca suntem pe pagina cosului
        await Expect(Page).ToHaveURLAsync(new Regex(".*/view_cart"));

        // site-ul afiseaza un span cu id empty_cart cand cosul e gol
        var emptyMessage = Page.Locator("#empty_cart");
        await Expect(emptyMessage).ToBeVisibleAsync();
        await Expect(emptyMessage).ToContainTextAsync("Cart is empty!");
    }

    // verificam ca toate linkurile din meniu functioneaza si duc unde trebuie
    [Test]
    public async Task TCCustom2_VerifyNavigationBarLinks()
    {
        await NavigateToHomePage();
        var homePage = new HomePage(Page);

        // verificam ca linkurile sunt vizibile in header
        await Expect(homePage.ProductsLink).ToBeVisibleAsync();
        await Expect(homePage.CartLink).ToBeVisibleAsync();
        await Expect(homePage.SignupLoginLink).ToBeVisibleAsync();
        await Expect(homePage.ContactUsLink).ToBeVisibleAsync();

        // testam Products
        await homePage.ClickProducts();
        await HandleAdsIfPresent();
        await Expect(Page).ToHaveURLAsync(new Regex(".*/products"));

        // testam Cart
        await Page.GotoAsync(BaseUrl);
        await HandleAdsIfPresent();
        await homePage.ClickCart();
        await HandleAdsIfPresent();
        await Expect(Page).ToHaveURLAsync(new Regex(".*/view_cart"));

        // testam Contact Us
        await Page.GotoAsync(BaseUrl);
        await HandleAdsIfPresent();
        await homePage.ClickContactUs();
        await HandleAdsIfPresent();
        await Expect(Page).ToHaveURLAsync(new Regex(".*/contact_us"));

        // testam Signup/Login
        await Page.GotoAsync(BaseUrl);
        await HandleAdsIfPresent();
        await homePage.ClickSignupLogin();
        await HandleAdsIfPresent();
        await Expect(Page).ToHaveURLAsync(new Regex(".*/login"));
    }

    // cautam ceva ce sigur nu exista si verificam ca nu apar rezultate
    [Test]
    public async Task TCCustom3_VerifySearchWithNoResults()
    {
        await NavigateToHomePage();

        var homePage = new HomePage(Page);
        await homePage.ClickProducts();
        await HandleAdsIfPresent();

        var productsPage = new ProductsPage(Page);
        await Expect(productsPage.AllProductsHeading).ToBeVisibleAsync();

        // cautam un termen care cu siguranta nu exista
        await productsPage.SearchForProduct("xyznonexistentproduct12345");
        await HandleAdsIfPresent();

        // heading-ul de cautare trebuie sa apara chiar si fara rezultate
        await Expect(productsPage.SearchedProductsHeading).ToBeVisibleAsync();

        // verificam ca nu s-a returnat niciun produs
        var resultCount = await productsPage.ProductCards.CountAsync();
        Assert.That(resultCount, Is.EqualTo(0), "Search for non-existent product should return 0 results");
    }
}