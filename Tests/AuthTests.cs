using AutomationExercise.Pages;
using AutomationExercise.TestSetup;
using System.Text.RegularExpressions;

namespace AutomationExercise.Tests;

// Teste pentru autentificare: inregistrare, login, logout si cazuri de eroare
[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class AuthTests : BaseTest
{
    // TC1 - verifica fluxul complet de inregistrare
    [Test]
    public async Task TC1_RegisterUser()
    {
        var regData = TestDataHelper.GetRegistrationData();

        // navigam la pagina principala
        await NavigateToHomePage();

        // dam click pe Signup/Login
        var homePage = new HomePage(Page);
        await homePage.ClickSignupLogin();
        await HandleAdsIfPresent();

        // verificam ca apare sectiunea de inregistrare
        var loginPage = new LoginSignupPage(Page);
        await Expect(loginPage.NewUserSignupHeading).ToBeVisibleAsync();

        // completam numele si emailul si trimitem formularul
        await loginPage.EnterSignupDetails(regData.Name, regData.Email);
        await HandleAdsIfPresent();

        // verificam ca am ajuns la formularul de informatii cont
        var signupForm = new SignupFormPage(Page);
        await Expect(signupForm.EnterAccountInfoHeading).ToBeVisibleAsync();

        // completam toate campurile si cream contul
        await signupForm.FillRegistrationForm(regData);
        await HandleAdsIfPresent();

        // verificam confirmarea crearii contului
        var accountCreated = new AccountCreatedPage(Page);
        await Expect(accountCreated.AccountCreatedHeading).ToBeVisibleAsync();

        await accountCreated.ClickContinue();
        await HandleAdsIfPresent();

        // verificam ca utilizatorul e logat
        await Expect(homePage.LoggedInAs).ToBeVisibleAsync();

        // stergem contul la final
        await homePage.ClickDeleteAccount();
        await HandleAdsIfPresent();

        // verificam confirmarea stergerii
        var accountDeleted = new AccountDeletedPage(Page);
        await Expect(accountDeleted.AccountDeletedHeading).ToBeVisibleAsync();
        await accountDeleted.ClickContinue();
    }

    // TC2 - inregistram un cont, ne delogam si testam loginul cu date corecte
    [Test]
    public async Task TC2_LoginUserWithCorrectCredentials()
    {
        // preconditie: cream un cont ca sa avem date valide de login
        var regData = TestDataHelper.GetRegistrationData();

        await NavigateToHomePage();
        var homePage = new HomePage(Page);
        await homePage.ClickSignupLogin();
        await HandleAdsIfPresent();

        var loginPage = new LoginSignupPage(Page);
        await loginPage.EnterSignupDetails(regData.Name, regData.Email);
        await HandleAdsIfPresent();

        var signupForm = new SignupFormPage(Page);
        await signupForm.FillRegistrationForm(regData);
        await HandleAdsIfPresent();

        var accountCreated = new AccountCreatedPage(Page);
        await accountCreated.ClickContinue();
        await HandleAdsIfPresent();

        // ne delogam ca sa putem testa loginul
        await homePage.ClickLogout();
        await HandleAdsIfPresent();

        // verificam ca suntem pe pagina de login
        await Expect(loginPage.LoginHeading).ToBeVisibleAsync();

        // introducem credentialele corecte si logam
        await loginPage.EnterLoginDetails(regData.Email, regData.Password);
        await HandleAdsIfPresent();

        // verificam ca loginul a reusit
        await Expect(homePage.LoggedInAs).ToBeVisibleAsync();

        // curatam contul la final
        await homePage.ClickDeleteAccount();
        await HandleAdsIfPresent();

        var accountDeleted = new AccountDeletedPage(Page);
        await Expect(accountDeleted.AccountDeletedHeading).ToBeVisibleAsync();
    }

    // TC3 - login cu date gresite, verificam mesajul de eroare
    [Test]
    public async Task TC3_LoginUserWithIncorrectCredentials()
    {
        await NavigateToHomePage();

        var homePage = new HomePage(Page);
        await homePage.ClickSignupLogin();
        await HandleAdsIfPresent();

        // verificam ca pagina de login e vizibila
        var loginPage = new LoginSignupPage(Page);
        await Expect(loginPage.LoginHeading).ToBeVisibleAsync();

        // introducem date incorecte
        await loginPage.EnterLoginDetails("fakeemail_nonexistent@test.com", "WrongPassword123");
        await HandleAdsIfPresent();

        // trebuie sa apara mesajul de eroare
        await Expect(loginPage.LoginErrorMessage).ToBeVisibleAsync();
    }

    // TC4 - verificam ca logout-ul functioneaza si redirectioneaza corect
    [Test]
    public async Task TC4_LogoutUser()
    {
        // preconditie: cream un cont
        var regData = TestDataHelper.GetRegistrationData();

        await NavigateToHomePage();
        var homePage = new HomePage(Page);
        await homePage.ClickSignupLogin();
        await HandleAdsIfPresent();

        var loginPage = new LoginSignupPage(Page);
        await loginPage.EnterSignupDetails(regData.Name, regData.Email);
        await HandleAdsIfPresent();

        var signupForm = new SignupFormPage(Page);
        await signupForm.FillRegistrationForm(regData);
        await HandleAdsIfPresent();

        var accountCreated = new AccountCreatedPage(Page);
        await accountCreated.ClickContinue();
        await HandleAdsIfPresent();

        // verificam ca suntem logati
        await Expect(homePage.LoggedInAs).ToBeVisibleAsync();

        // dam logout
        await homePage.ClickLogout();
        await HandleAdsIfPresent();

        // verificam ca am ajuns pe pagina de login
        await Expect(Page).ToHaveURLAsync(new Regex(".*/login"));
        await Expect(loginPage.LoginHeading).ToBeVisibleAsync();

        // curatam contul
        await loginPage.EnterLoginDetails(regData.Email, regData.Password);
        await HandleAdsIfPresent();
        await homePage.ClickDeleteAccount();
    }

    // TC5 - incercam sa ne inregistram cu un email deja folosit
    [Test]
    public async Task TC5_RegisterUserWithExistingEmail()
    {
        // preconditie: cream un cont
        var regData = TestDataHelper.GetRegistrationData();

        await NavigateToHomePage();
        var homePage = new HomePage(Page);
        await homePage.ClickSignupLogin();
        await HandleAdsIfPresent();

        var loginPage = new LoginSignupPage(Page);
        await loginPage.EnterSignupDetails(regData.Name, regData.Email);
        await HandleAdsIfPresent();

        var signupForm = new SignupFormPage(Page);
        await signupForm.FillRegistrationForm(regData);
        await HandleAdsIfPresent();

        var accountCreated = new AccountCreatedPage(Page);
        await accountCreated.ClickContinue();
        await HandleAdsIfPresent();

        // ne delogam si incercam sa inregistram acelasi email
        await homePage.ClickLogout();
        await HandleAdsIfPresent();

        // Re-initializam loginPage pentru a ne asigura ca elementele sunt detectate dupa logout
        loginPage = new LoginSignupPage(Page);
        await Expect(loginPage.NewUserSignupHeading).ToBeVisibleAsync();

        // folosim acelasi email cu alt nume
        await loginPage.EnterSignupDetails("AnotherUser", regData.Email);
        await HandleAdsIfPresent();

        // trebuie sa apara eroarea de email existent
        await Expect(loginPage.SignupErrorMessage).ToBeVisibleAsync();

        // curatam contul
        await loginPage.EnterLoginDetails(regData.Email, regData.Password);
        await HandleAdsIfPresent();
        await homePage.ClickDeleteAccount();
    }
}