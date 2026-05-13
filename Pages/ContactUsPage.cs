using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the Contact Us page (https://automationexercise.com/contact_us).
/// </summary>
public class ContactUsPage
{
    private readonly IPage _page;

    public ContactUsPage(IPage page)
    {
        _page = page;
    }

    public ILocator GetInTouchHeading => _page.Locator("h2:has-text('Get In Touch')");
    public ILocator NameInput => _page.Locator("[data-qa='name']");
    public ILocator EmailInput => _page.Locator("[data-qa='email']");
    public ILocator SubjectInput => _page.Locator("[data-qa='subject']");
    public ILocator MessageInput => _page.Locator("[data-qa='message']");
    public ILocator UploadFileInput => _page.Locator("input[name='upload_file']");
    public ILocator SubmitButton => _page.Locator("[data-qa='submit-button']");
    public ILocator SuccessMessage => _page.Locator(".alert-success, div.status").First;
    public ILocator HomeButton => _page.Locator("a:has-text('Home')").First;

    /// <summary>
    /// Fills in the Contact Us form with the provided details.
    /// </summary>
    public async Task FillContactForm(string name, string email, string subject, string message)
    {
        await NameInput.FillAsync(name);
        await EmailInput.FillAsync(email);
        await SubjectInput.FillAsync(subject);
        await MessageInput.FillAsync(message);
    }

    /// <summary>
    /// Uploads a file in the Contact Us form.
    /// </summary>
    public async Task UploadFile(string filePath)
    {
        await UploadFileInput.SetInputFilesAsync(filePath);
    }

    /// <summary>
    /// Clicks the Submit button. Handles the browser dialog (OK button) that appears.
    /// </summary>
    public async Task SubmitForm()
    {
        // The submit triggers a JS confirm dialog. We must accept it.
        // RunAndWaitForConsoleMessageAsync or page.Once pattern
        _page.Dialog += async (_, dialog) =>
        {
            await dialog.AcceptAsync();
        };

        await SubmitButton.ClickAsync();
        // Wait for the page to process the submission
        await _page.WaitForTimeoutAsync(1000);
    }

    /// <summary>
    /// Clicks the Home button to navigate back to the home page.
    /// </summary>
    public async Task ClickHome()
    {
        await HomeButton.ClickAsync();
    }
}
