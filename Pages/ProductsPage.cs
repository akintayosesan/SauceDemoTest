using OpenQA.Selenium;
using System;
using System.Linq;

namespace SauceDemoTest.Pages
{
    public class ProductsPage
    {
        private readonly IWebDriver _driver;

        public ProductsPage(IWebDriver driver)
        {
            _driver = driver;
        }

        private By InventoryItems => By.ClassName("inventory_item");

        public void AddHighestPricedItemToCart()
        {
            var items = _driver.FindElements(InventoryItems);

            var highestPricedItem = items
                .Select(item => new
                {
                    Element = item,
                    Price = Convert.ToDecimal(
                        item.FindElement(By.ClassName("inventory_item_price"))
                            .Text.Replace("$", ""))
                })
                .OrderByDescending(x => x.Price)
                .First();

            var addButton = highestPricedItem.Element.FindElement(By.TagName("button"));
            addButton.Click();
        }
    }
}
