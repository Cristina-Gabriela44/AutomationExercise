using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AutomationExercise.Pages;
using AutomationExercise.TestSetup;
using Microsoft.Playwright;
using NUnit.Framework;

namespace AutomationExercise.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ContactUsTests : BaseTest
{
    // TC6 - completam formularul de contact si verificam trimiterea cu succes
    [Test]
    public async Task TC6_ContactUsForm()
    {
        await NavigateToHomePage();

        // mergem la pagina Contact Us
        var homePage = new HomePage(Page);
        await homePage.ClickContactUs();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await HandleAdsIfPresent();

        // verificam ca pagina s-a incarcat corect
        var contactPage = new ContactUsPage(Page);
        await Expect(contactPage.GetInTouchHeading)
            .ToBeVisibleAsync(new() { Timeout = 15000 });

        // completam campurile formularului
        await contactPage.FillContactForm(
            name: "Test User",
            email: "testcontact@testmail.com",
            subject: "Test Subject - Automation",
            message: "This is an automated test message to verify the contact form works correctly."
        );

        // cream un fisier temporar pentru upload
        var testFilePath = Path.Combine(Path.GetTempPath(), "test_upload.txt");

        try
        {
            await File.WriteAllTextAsync(testFilePath, "This is a test file for upload verification.");
            await contactPage.UploadFile(testFilePath);

            // scoatem reclamele inainte de submit ca sa nu blocheze butonul
            await HandleAdsIfPresent();

            // eliminam prin JS toate iframe-urile si overlay-urile ramase
            await Page.EvaluateAsync(@"() => {
                // Remove iframes (ads)
                document.querySelectorAll('iframe').forEach(el => el.remove());
                // Remove fixed/absolute overlays
                document.querySelectorAll('div[style*=""position: fixed""], div[style*=""position:fixed""]')
                    .forEach(el => el.remove());
                // Remove common ad container classes
                document.querySelectorAll(
                    '.adsbygoogle, #ad_position_box, .overlay, [id*=""google_ads""], [id*=""aswift""]'
                ).forEach(el => el.remove());
            }");

            // inregistram handler-ul pentru dialog inainte de click
            Page.Dialog += async (_, dialog) =>
            {
                await dialog.AcceptAsync();
            };

            // folosim JS click ca sa fim siguri ca ajunge la buton
            await contactPage.SubmitButton.EvaluateAsync("btn => btn.click()");

            // asteptam mesajul de succes, timeout mai mare pentru retea lenta
            var successLocator = Page.Locator(".status.alert-success");
            await Expect(successLocator).ToBeVisibleAsync(new() { Timeout = 20000 });
            await Expect(successLocator)
                .ToContainTextAsync("Your details have been submitted successfully");

            // dam click pe Home si verificam ca ne-am intors pe pagina principala
            await contactPage.ClickHome();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await HandleAdsIfPresent();
            await Expect(Page).ToHaveURLAsync(
                new Regex(@".*automationexercise\.com/?(\?.*|#.*)?$"),
                new() { Timeout = 15000 });
        }
        finally
        {
            // stergem fisierul temporar indiferent de rezultat
            if (File.Exists(testFilePath))
                File.Delete(testFilePath);
        }
    }
}