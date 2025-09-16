# 🚀 SauceDemo Automated Test Framework (C# + Selenium + NUnit)

This project is an automated test framework built with **C#**, **Selenium WebDriver**, and **NUnit**.  
It automates a test case on [SauceDemo](https://www.saucedemo.com):

**Test Flow:**
1. Navigate to SauceDemo.  
2. Log in using test credentials.  
3. Find the highest-priced product (without using the “Sort By” feature).  
4. Add it to the cart.  
5. Verify that the cart contains 1 item.  

---

## 📂 Project Structure

```
SauceDemoTest/
│   SauceDemoTest.csproj
│   README.md
│
├── Pages/         # Page Object Model classes
│   LoginPage.cs
│   ProductsPage.cs
│
├── Tests/         # NUnit test cases
│   TestSauceDemo.cs
│
└── Utilities/     # WebDriver setup/teardown
    DriverFactory.cs
```

---

## 🛠️ Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)  
- [Google Chrome](https://www.google.com/chrome/)  
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)  
- [Git](https://git-scm.com/downloads)  

---

## 📦 Setup

Clone the repo and install dependencies:

```bash
git clone https://github.com/<akintayosesan>/SauceDemoTest.git
cd SauceDemoTest
dotnet restore
```

Required NuGet packages:
```bash
dotnet add package Selenium.WebDriver
dotnet add package Selenium.WebDriver.ChromeDriver
dotnet add package NUnit
dotnet add package NUnit3TestAdapter
dotnet add package Microsoft.NET.Test.Sdk
```

---

## ▶️ Running the Test

Run from the command line:

```bash
dotnet test
```

✅ The test will:
- Launch Chrome  
- Log in with `standard_user / secret_sauce`  
- Add the highest-priced product to the cart  
- Assert the cart badge shows **1 item**  

---

## 🔄 Continuous Integration

This repo includes a **GitHub Actions workflow** (`.github/workflows/ci.yml`) to:  
- Build the project  
- Run the Selenium test in **headless Chrome** on Ubuntu runners  

You can view test runs in the **Actions tab** of the repo.  

---

## 📚 Talking Points for Interview

- **Why Selenium WebDriver?** → Cross-browser, widely used for UI automation.  
- **Why NUnit?** → Lightweight and integrates well with .NET projects.  
- **Why Page Object Model?** → Clean separation of concerns, maintainable tests.  
- **CI Integration** → Tests run automatically on each push/pull request.  

---
  
