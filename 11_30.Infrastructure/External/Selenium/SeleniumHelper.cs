using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_30.Infrastructure.External.Selenium
{
    public static class SeleniumHelper
    {
        // SafeFind：在可选的 parent 内查找元素，返回可见元素或 null
        public static IWebElement SafeFind(WebDriverWait wait, By by, IWebElement parent = null)
        {
            try
            {
                return wait.Until(d =>
                {
                    try
                    {
                        IWebElement el = parent == null ? d.FindElement(by) : parent.FindElement(by);
                        return (el != null && el.Displayed) ? el : null;
                    }
                    catch
                    {
                        return null;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                return null;
            }
        }

        // SafeClick overload：按 By 定位并点击
        public static bool SafeClick(IWebDriver driver, WebDriverWait wait, By by, int attempts = 2)
        {
            for (int i = 0; i < attempts; i++)
            {
                try
                {
                    var el = wait.Until(ExpectedConditions.ElementToBeClickable(by));
                    el.Click();
                    return true;
                }
                catch (StaleElementReferenceException)
                {
                    continue;
                }
                catch (WebDriverTimeoutException)
                {
                    return false;
                }
                catch (ElementClickInterceptedException)
                {
                    // 尝试 JS 点击一次
                    try
                    {
                        var el = driver.FindElement(by);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", el);
                        return true;
                    }
                    catch
                    {
                        continue;
                    }
                }
            }
            return false;
        }

        // SafeClick overload：传入 IWebElement（尝试普通点击，失败尝试 JS 点击）
        public static bool SafeClick(IWebDriver driver, WebDriverWait wait, IWebElement element, int attempts = 2)
        {
            for (int i = 0; i < attempts; i++)
            {
                try
                {
                    bool ready = wait.Until(d =>
                    {
                        try { return element.Displayed && element.Enabled; }
                        catch { return false; }
                    });

                    if (!ready) return false;

                    try
                    {
                        element.Click();
                        return true;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                    catch (ElementClickInterceptedException)
                    {
                        // JS 点击回退
                        try
                        {
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                            return true;
                        }
                        catch
                        {
                            continue;
                        }
                    }
                }
                catch (WebDriverTimeoutException)
                {
                    return false;
                }
            }
            return false;
        }

        // SafeSendKeys overload：By
        public static bool SafeSendKeys(IWebDriver driver, WebDriverWait wait, By by, string text, int attempts = 2)
        {
            for (int i = 0; i < attempts; i++)
            {
                var el = SafeFind(wait, by);
                if (el == null) return false;
                try
                {
                    el.Clear();
                    el.SendKeys(text);
                    return true;
                }
                catch (StaleElementReferenceException)
                {
                    continue;
                }
            }
            return false;
        }

        // SafeSendKeys overload：IWebElement
        public static bool SafeSendKeys(IWebDriver driver, WebDriverWait wait, IWebElement element, string text, int attempts = 2)
        {
            for (int i = 0; i < attempts; i++)
            {
                try
                {
                    bool ready = wait.Until(d =>
                    {
                        try { return element.Displayed && element.Enabled; }
                        catch { return false; }
                    });

                    if (!ready) return false;

                    element.Clear();
                    element.SendKeys(text);
                    return true;
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
                catch (WebDriverTimeoutException)
                {
                    return false;
                }
            }
            return false;
        }
    }

}
