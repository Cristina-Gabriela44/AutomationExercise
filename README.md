-AutomationExercise — Playwright C# Test Automation Project

-Overview
This project contains automated UI tests for [Automation Exercise](https://automationexercise.com/) built with **Playwright** and **C#** using the **NUnit** test framework.

-Project Structure

  TestSetup/ – Contains the base configuration and data helpers.
BaseTest.cs – Main setup for navigation and ad handling.
TestDataHelper.cs – Used for generating random user data.

  Pages/ – Page Object Model (POM) classes for better code reusability.
Includes classes like HomePage.cs, LoginSignupPage.cs, SignupFormPage.cs, ProductsPage.cs, etc.

  Tests/ – The actual test cases grouped by site functionality:
AuthTests.cs – Covers Registration, Login, and Logout flows.
ContactUsTests.cs, ProductTests.cs, CartTests.cs, and SubscriptionTests.cs.
BonusTests.cs – Custom scenarios.

  .runsettings – Configuration file for Playwright browser settings.

  README.md – Project documentation.

-Test Cases Automated

| Test File | Test Cases | Area |
|-----------|------------|------|
| AuthTests.cs | TC1, TC2, TC3, TC4, TC5 | User Registration, Login, Logout |
| ContactUsTests.cs | TC6 | Contact Us Form |
| ProductTests.cs | TC8, TC9 | Products & Search |
| CartTests.cs | TC12 | Shopping Cart |
| SubscriptionTests.cs | TC10 | Email Subscription |
| BonusTests.cs | 3 custom tests | Empty Cart, Nav Links, No-Result Search |

