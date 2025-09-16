using NUnit.Framework;
using SauceDemoTest.Utilities;
using SauceDemoTest.Pages;

namespace SauceDemoTest.Tests
{
    [TestFixture]
    public class TestSauceDemo
    {
        [SetUp]
        public void Setup()
        {
            DriverFactory.GetDriver();
        }

        [Test]
        public void AddHighestPricedItemToCart()
        {
            var driver = DriverFactory.GetDriver();

            var loginPage = new LoginPage(driver);
            loginPage.NavigateToSite();
            loginPage.Login("standard_user", "secret_sauce");

            var productsPage = new ProductsPage(driver);
            productsPage.AddHighestPricedItemToCart();

            // Assertion: Verify cart badge shows 1 item
            var cartBadge = driver.FindElement(By.ClassName("shopping_cart_badge")).Text;
            Assert.AreEqual("1", cartBadge, "Cart should contain 1 item after adding highest priced product.");
        }

        [TearDown]
        public void TearDown()
        {
            DriverFactory.QuitDriver();
        }
    }
}
