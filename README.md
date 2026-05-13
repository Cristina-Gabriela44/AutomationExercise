-AutomationExercise — Playwright C# Test Automation Project

-Overview
This project contains automated UI tests for [Automation Exercise](https://automationexercise.com/) built with **Playwright** and **C#** using the **NUnit** test framework.

-Project Structure

AutomationExercise/
├── TestSetup/
│   ├── BaseTest.cs            # Base class: navigation, ad handling, helpers
│   └── TestDataHelper.cs      # Random test data generators
├── Pages/                     # Page Object Model classes
│   ├── HomePage.cs
│   ├── LoginSignupPage.cs
│   ├── SignupFormPage.cs
│   ├── AccountCreatedPage.cs
│   ├── AccountDeletedPage.cs
│   ├── ProductsPage.cs
│   ├── CartPage.cs
│   └── ContactUsPage.cs
├── Tests/                     # Test files grouped by functionality
│   ├── AuthTests.cs           # TC1, TC2, TC3, TC4, TC5 (Registration & Login)
│   ├── ContactUsTests.cs      # TC6 (Contact Us Form)
│   ├── ProductTests.cs        # TC8, TC9 (Products & Search)
│   ├── CartTests.cs           # TC12 (Add to Cart)
│   ├── SubscriptionTests.cs   # TC10 (Email Subscription)
│   └── BonusTests.cs          # Custom test scenarios
├── .runsettings               # Playwright browser config
└── README.md

-Test Cases Automated

| Test File | Test Cases | Area |
|-----------|------------|------|
| AuthTests.cs | TC1, TC2, TC3, TC4, TC5 | User Registration, Login, Logout |
| ContactUsTests.cs | TC6 | Contact Us Form |
| ProductTests.cs | TC8, TC9 | Products & Search |
| CartTests.cs | TC12 | Shopping Cart |
| SubscriptionTests.cs | TC10 | Email Subscription |
| BonusTests.cs | 3 custom tests | Empty Cart, Nav Links, No-Result Search |

