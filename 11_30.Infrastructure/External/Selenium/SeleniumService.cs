using _11_30.Domain.Repositories;
using _11_30.Domain.Services;
using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Support.Extensions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System.Collections.ObjectModel;
using static _11_30.Infrastructure.External.Selenium.SeleniumHelper;

namespace _11_30.Infrastructure.External.Selenium
{
    public class SeleniumService : ISeleniumService
    {
        private readonly IQuestionBankRepository _questionBankRepository;
        private readonly IQuestionBankDomainService _questionsService;
        private readonly IConfiguration _configuration;
        public SeleniumService(IQuestionBankRepository questionsRepository, IQuestionBankDomainService questionsService, IConfiguration configuration)
        {
            _questionBankRepository = questionsRepository;
            _questionsService = questionsService;
            _configuration = configuration;
        }

        /// <summary>
        /// 点击答案
        /// </summary>
        /// <param name="questionType">题目类型</param>
        /// <param name="answers">答案</param>
        /// <param name="options">题目选项</param>
        /// <param name="driver"></param>
        /// <param name="driverWait"></param>
        public void LxChoiceAnswer(string questionType, List<int> answers, ReadOnlyCollection<IWebElement> options, IWebDriver driver, WebDriverWait driverWait)
        {
            foreach (var answer in answers)
            {
                if ((int)answer <= options.Count() - 1)
                {
                    driver.ExecuteJavaScript("arguments[0].click();", options[answer]);
                }
            }
            //多选题点击确定
            if (questionType == "多选题")
            {
                driverWait.Until(ExpectedConditions.ElementExists(By.XPath("//*[@id=\"QuestionWrap\"]/div[2]/div/div/div/div/span"))).Click();
            }
        }

        /// <summary>
        /// 创建Driver
        /// </summary>
        /// <param name="driverName"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public IWebDriver CreateDriver(string driverName)
        {
            //获取浏览器配置文件
            var DriverSection = _configuration.GetSection("DriverOption");
            if (driverName == "Chrome")
            {
                var driver = DriverSection.GetSection("ChromeDriver").Value;
                var options = new ChromeOptions();
                //读取启动参数列表
                var args = DriverSection.GetSection("Arguments").Get<string[]>();
                if (args != null)
                {
                    //添加参数
                    options.AddArguments(args);
                }
                if (driver == string.Empty)
                    //测试环境不需要driver
                    return new ChromeDriver(options);
                ChromeDriver chromeDriver = new ChromeDriver(driver, options);
                return chromeDriver;
            }
            else if (driverName == "Edge")
            {
                var options = new EdgeOptions();
                EdgeDriver edgeDriver = new EdgeDriver(options);
                return edgeDriver;
            }
            else if (driverName == "Docker")
            {
                var options = new ChromeOptions();
                options.AddArgument("--disable-blink-features=AutomationControlled"); // 躲避检测
                options.AddArgument("--headless=new"); // 可选：无头模式
                options.AddArgument("--no-sandbox");
                options.AddArgument("--disable-dev-shm-usage");
                var driver = new RemoteWebDriver(new Uri("http://localhost:4444/wd/hub"), options);
                return driver;
            }
            else
            {
                throw new NotImplementedException();
            }
        }

        /// <summary>
        /// 登录乐学网
        /// </summary>
        /// <param name="driverWait"></param>
        /// <param name="userName">用户名</param>
        /// <param name="passWord">密码</param>
        public void LxLogin(WebDriverWait driverWait, string userName, string passWord)
        {
            //获取账号输入框，输入账号
            //IWebElement userInputEL = driverWait.Until(ExpectedConditions.ElementExists(By.Id("loginName")));
            IWebElement userInputEL = SeleniumHelper.SafeFind(driverWait, By.Id("loginName"));
            if (userInputEL == null)
                throw new Exception("未找到用户名输入框，无法继续。");
            userInputEL.SendKeys($"{userName}");
            //获取密码输入框，输入密码
            //IWebElement passInputEL = driverWait.Until(ExpectedConditions.ElementExists(By.Id("password")));
            IWebElement passInputEL = SeleniumHelper.SafeFind(driverWait, By.Id("password"));
            if (passInputEL == null)
                throw new Exception("未找到密码输入框，无法继续。");
            passInputEL.SendKeys($"{passWord}");
            //登录
            //IWebElement loginBtn = driverWait.Until(ExpectedConditions.ElementExists(By.XPath("//*[@id=\"div4\"]/input")));
            IWebElement loginBtn = SeleniumHelper.SafeFind(driverWait, By.XPath("//*[@id=\"div4\"]/input"));
            if (loginBtn == null)
                throw new Exception("未找到登录按钮，无法继续。");
            loginBtn.Click();
            //验证
            Thread.Sleep(5000);
            //IWebElement verifyBtn = driverWait.Until(ExpectedConditions.ElementExists(By.XPath("//*[@id=\"dialog-content\"]/div/input[1]")));
            IWebElement verifyBtn = SeleniumHelper.SafeFind(driverWait, By.XPath("//*[@id=\"dialog-content\"]/div/input[1]"));
            if (verifyBtn == null)
                throw new Exception("未找到验证按钮，账号密码可能存在错误，无法继续。");
            verifyBtn.Click();
        }
        /// <summary>
        /// 进入下一轮答题
        /// </summary>
        /// <param name="driverWait"></param>
        public void LxNextRoundQuestion(WebDriverWait driverWait)
        {
            //进入下一轮答题
            Thread.Sleep(5000);
            driverWait.Until(ExpectedConditions.ElementExists(By.XPath("//*[@id=\"practise__wrap\"]/div/section")));
            //获取准确率
            string accuracy = driverWait.Until(ExpectedConditions.ElementExists(By.XPath("//*[@id=\"practise__wrap\"]/div/section/div[2]/div[1]/span[2]"))).Text;
            //driverWait.Until(ExpectedConditions.ElementExists(By.XPath("//*[@id=\"practise__wrap\"]/div/section/div[3]"))).Click();
            var nextRoundBtn = SeleniumHelper.SafeFind(driverWait, By.XPath("//*[@id=\"practise__wrap\"]/div/section/div[3]"));
            if (nextRoundBtn == null)
                throw new Exception("未找到下一轮按钮，无法继续。");
            nextRoundBtn.Click();
        }

        /// <summary>
        /// 打开URL
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public async Task GotoUrlAsync(IWebDriver driver, string url)
        {
            await driver.Navigate().GoToUrlAsync(url);
        }

        /// <summary>
        /// 进入LX答题路径
        /// </summary>
        /// <param name="driverWait"></param>
        /// <param name="driver"></param>
        public void LxStartAnsweringQuestions(WebDriverWait driverWait, IWebDriver driver, string xPath)
        {
            //切换iframe
            var iframe = driverWait.Until(ExpectedConditions.ElementExists(By.XPath("//*[@id=\"app\"]/div/div/div[1]/div/iframe")));
            //var iframe = SeleniumHelper.SafeFind(driverWait, By.XPath("//*[@id=\"app\"]/div/div/div[1]/div/iframe"));
            if (iframe == null)
            {
                throw new Exception("切换至答题iframe失败！");
            }
            driver.SwitchTo().Frame(iframe);
            //定位答题入口
            //driverWait.Until(ExpectedConditions.ElementExists(By.XPath(xPath))).Click();
            var entrance = SeleniumHelper.SafeFind(driverWait, By.XPath(xPath));
            if (entrance == null)
            {
                throw new Exception($"未找到答题入口，请检查xpath{xPath}是否正确！");
            }
            entrance.Click();
            //driverWait.Until(ExpectedConditions.ElementExists(By.XPath("//*[@id=\"app\"]/div/footer/div[1]/i/i"))).Click();
            var label = SeleniumHelper.SafeFind(driverWait, By.XPath("//*[@id=\"app\"]/div/footer/div[1]/i/i"));
            if (label == null)
            {
                throw new Exception("未找到答题标签，请检查页面是否正确加载！");
            }
            label.Click();
            Thread.Sleep(2000);
        }

        /// <summary>
        /// 创建DriverWait
        /// </summary>
        /// <param name="driver"></param>
        /// <returns></returns>
        public WebDriverWait CreateDriverWait(IWebDriver driver)
        {
            WebDriverWait driverWait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            return driverWait;
        }

        /// <summary>
        /// 登录E+
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="driverWait"></param>
        /// <param name="userName"></param>
        /// <param name="passWord"></param>
        /// <exception cref="Exception"></exception>
        public void EJiaLogin(IWebDriver driver, WebDriverWait driverWait, string userName, string passWord)
        {
            // 点击登录入口
            var loginBtn = SafeFind(driverWait, By.XPath("//*[@id=\"app\"]/div[1]/div[1]/div[2]/div[1]/span[2]"));
            if (loginBtn == null)
                throw new Exception("未找到登录按钮，无法继续。");
            loginBtn.Click();

            // 输入用户名
            var userInputEl = SafeFind(driverWait, By.Id("email"));
            if (userInputEl == null)
                throw new Exception("未找到用户名输入框。");
            userInputEl.Clear();
            userInputEl.SendKeys(userName);

            // 输入密码
            var passInputEl = SafeFind(driverWait, By.Id("password"));
            if (passInputEl == null)
                throw new Exception("未找到密码输入框。");
            passInputEl.Clear();
            passInputEl.SendKeys(passWord);

            // 点击登录按钮
            var submitBtn = SafeFind(driverWait, By.Id("log-btn"));
            if (submitBtn == null)
                throw new Exception("未找到登录提交按钮。");
            submitBtn.Click();

            // 等待一段时间，看是否跳转成功
            //driverWait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").ToString() == "complete");
            Thread.Sleep(3000);
            driver.Navigate().Refresh();
            Thread.Sleep(2000);
            var msgEl = SafeFind(driverWait, By.XPath("/html/body/header/div[2]/div/div[3]/ul/li[2]/span"));
            if (msgEl == null)
                throw new Exception("登录可能失败：未找到用户消息区域。");
        }

        /// <summary>
        /// 开始新闻阅读
        /// </summary>
        /// <param name="driverWait"></param>
        /// <param name="driver"></param>
        /// <param name="newsType"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="iFrame"></param>
        /// <exception cref="Exception"></exception>
        public void EJiaStartReadNews(WebDriverWait driverWait, IWebDriver driver, string newsType, DateTime startDate, DateTime endDate, IWebElement iFrame)
        {
            var chatPanel = driver.FindElement(By.XPath("//*[@id=\"msg-list\"]"));
            if (chatPanel == null)
                throw new Exception("奇怪，查询不到消息列表呢");
            Thread.Sleep(3000);

            //var newsButton = driverWait.Until(d => d.FindElement(By.XPath($"//span[text()='{newsType}']")));
            var newsButton = SafeFind(driverWait, By.XPath($"//span[text()='{newsType}']"));
            if (newsButton == null)
                throw new Exception("检查一下你的新闻有没有置顶呀，我怎么找不到呢！");
            //进入新闻
            newsButton.Click();
            Thread.Sleep(2000);
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            int previousItemCount = 0;
            bool exit = false;
            while (true)
            {
                //寻找新闻列表（一天的新闻）
                var chatItems = driver.FindElements(By.CssSelector(".chat-item"));
                if (chatPanel == null)
                    throw new Exception("没查询到新闻列表呢");
                if (chatItems.Count == previousItemCount)
                {
                    driver.SwitchTo().Frame(iFrame);
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollBy(0, -100000);", chatPanel);
                }

                for (int i = chatItems.Count - 1 - previousItemCount; i >= 0; i--)
                {
                    var chatItem = chatItems[i];
                    try
                    {
                        var timeElem = chatItem.FindElement(By.CssSelector(".send-time"));
                        string timeText = timeElem.Text.Trim();
                        timeText = "2025-" + timeText;
                        var sendTime = DateTime.Parse(timeText);

                        if (sendTime >= startDate && sendTime < endDate)
                        {

                            // 查找 news-list 下第一个 news-li 并点击
                            var newsas = chatItem.FindElements(By.TagName("a"));
                            foreach (var newsa in newsas)
                            {
                                newsa.Click();
                                // 获取所有打开的窗口句柄
                                var allHandles1 = driver.WindowHandles;
                                var qty = allHandles1.Count;
                                string mainHandle = allHandles1[0];
                                string currentHandle = allHandles1[qty - 1];
                                driver.SwitchTo().Window(currentHandle);
                                // 滚动到底部触发懒加载
                                ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollTo(0, document.body.scrollHeight);");
                                // 等待点赞按钮可点击
                                var praiseBtn = SafeFind(driverWait, By.CssSelector("div.oper-area span.praise-num"));
                                if (praiseBtn != null)
                                    // 点击点赞按钮
                                    praiseBtn?.Click();
                                // var praiseBtn = driverWait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("div.oper-area span.praise-num")));
                                // 切换回第一个窗口
                                driver.Close();
                                driver.SwitchTo().Window(mainHandle);
                                driver.SwitchTo().Frame(iFrame);
                            }
                        }
                        else
                        {
                            exit = true;
                            break;
                        }
                    }
                    catch (NoSuchElementException)
                    {
                        continue;
                    }
                }
                if (exit)
                {
                    break;
                }
                Thread.Sleep(1000);
                // 获取所有打开的窗口句柄
                var allHandles = driver.WindowHandles;
                string firstHandle = allHandles[0];

                //关闭除第一个以外的所有窗口
                //for (int i = allHandles.Count - 1; i > 0; i--)
                //{
                //    driver.SwitchTo().Window(allHandles[i]);
                //    driver.Close();
                //}

                // 切换回第一个窗口
                driver.SwitchTo().Window(firstHandle);
                // 向上滚动加载更多

                driver.SwitchTo().Frame(iFrame);
                // 执行滚动
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollBy(0, -100000);", chatPanel);
                Thread.Sleep(1000);

                // 如果没有新增元素，跳出
                if (chatItems.Count == previousItemCount)
                    break;

                previousItemCount = chatItems.Count;
            }
        }

        /// <summary>
        /// 进入消息
        /// </summary>
        /// <param name="driverWait"></param>
        /// <param name="driver"></param>
        /// <returns></returns>
        public IWebElement EJiaEnterMsg(WebDriverWait driverWait, IWebDriver driver)
        {
            driverWait.Until(ExpectedConditions.ElementExists(By.XPath("/html/body/header/div[2]/div/div[3]/ul/li[2]/span"))).Click();
            var iFrame = driver.FindElement(By.XPath("/html/body/div[1]/iframe[2]"));
            driver.SwitchTo().Frame(iFrame);
            return iFrame;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driverWait"></param>
        public void EJiaPrase(WebDriverWait driverWait)
        {
            driverWait.Until(ExpectedConditions.ElementExists(By.XPath("//*[@id=\"__nuxt\"]/section/div[2]/div[1]/div[2]/p/span[2]"))).Click();
        }
    }
}
