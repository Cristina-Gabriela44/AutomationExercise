using AutomationExercise.Pages;
using AutomationExercise.TestSetup;

namespace AutomationExercise.Tests;

// Teste pentru abonarea la newsletter din footer
[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class SubscriptionTests : BaseTest
{
    // TC10 - verificam ca abonarea functioneaza si apare mesajul de confirmare
    [Test]
    public async Task TC10_VerifySubscriptionInHomePage()
    {
        await NavigateToHomePage();
        var homePage = new HomePage(Page);

        // scrollam pana la footer
        await ScrollToElement(homePage.SubscriptionHeading);

        // verificam ca sectiunea de abonare e vizibila
        await Expect(homePage.SubscriptionHeading).ToBeVisibleAsync();

        // introducem un email generat si trimitem
        await homePage.SubscribeWithEmail(TestDataHelper.GenerateEmail());

        // verificam mesajul de succes
        await Expect(homePage.SubscriptionSuccessMessage).ToBeVisibleAsync();
        await Expect(homePage.SubscriptionSuccessMessage).ToContainTextAsync("You have been successfully subscribed!");
    }
}