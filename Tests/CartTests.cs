using AutomationExercise.Pages;
using AutomationExercise.TestSetup;

namespace AutomationExercise.Tests;

// Teste pentru cosul de cumparaturi
[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CartTests : BaseTest
{
    // TC12 - adaugam doua produse si verificam ca apar corect in cos
    [Test]
    public async Task TC12_AddProductsInCart()
    {
        await NavigateToHomePage();

        // mergem la pagina de produse
        var homePage = new HomePage(Page);
        await homePage.ClickProducts();
        await HandleAdsIfPresent();

        // adaugam primul produs, folosim Force click ca sa evitam problemele cu reclamele
        await HandleAdsIfPresent();
        var firstAddBtn = Page.Locator(".features_items .col-sm-4").Nth(0).Locator("a.add-to-cart").First;
        await firstAddBtn.ClickAsync(new() { Force = true });
        await Page.WaitForTimeoutAsync(1500);

        // continuam cumparaturile din modal
        var continueBtn = Page.Locator("button.close-modal");
        await Expect(continueBtn).ToBeVisibleAsync(new() { Timeout = 5000 });
        await continueBtn.ClickAsync();
        await Page.WaitForTimeoutAsync(500);

        // adaugam al doilea produs
        await HandleAdsIfPresent();
        var secondAddBtn = Page.Locator(".features_items .col-sm-4").Nth(1).Locator("a.add-to-cart").First;
        await secondAddBtn.ClickAsync(new() { Force = true });
        await Page.WaitForTimeoutAsync(1500);

        // de data asta mergem la cos
        var viewCartLink = Page.Locator("#cartModal a[href='/view_cart']");
        await Expect(viewCartLink).ToBeVisibleAsync(new() { Timeout = 5000 });
        await viewCartLink.ClickAsync();
        await HandleAdsIfPresent();

        // verificam ca sunt exact 2 produse in cos
        var cartPage = new CartPage(Page);
        await Page.WaitForTimeoutAsync(1000);
        var itemCount = await cartPage.GetCartItemCount();
        Assert.That(itemCount, Is.EqualTo(2), "Cart should contain exactly 2 products");

        // verificam pretul, cantitatea si totalul pentru primul produs
        var price1 = await cartPage.GetItemPrice(0);
        var qty1 = await cartPage.GetItemQuantity(0);
        var total1 = await cartPage.GetItemTotal(0);
        Assert.That(price1, Is.Not.Empty, "First product price should be visible");
        Assert.That(qty1.Trim(), Is.EqualTo("1"), "First product quantity should be 1");
        Assert.That(total1, Is.Not.Empty, "First product total should be visible");

        // acelasi lucru pentru al doilea produs
        var price2 = await cartPage.GetItemPrice(1);
        var qty2 = await cartPage.GetItemQuantity(1);
        var total2 = await cartPage.GetItemTotal(1);
        Assert.That(price2, Is.Not.Empty, "Second product price should be visible");
        Assert.That(qty2.Trim(), Is.EqualTo("1"), "Second product quantity should be 1");
        Assert.That(total2, Is.Not.Empty, "Second product total should be visible");

        // cand cantitatea e 1, pretul si totalul trebuie sa fie egale
        Assert.That(price1.Trim(), Is.EqualTo(total1.Trim()), "Price and total should match when quantity is 1");
        Assert.That(price2.Trim(), Is.EqualTo(total2.Trim()), "Price and total should match when quantity is 1");
    }
}