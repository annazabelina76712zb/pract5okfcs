using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
namespace TestProject_5
{
    public class WebTest
    {
        IWebDriver _webdriver = new ChromeDriver();
        public void Dispose()
        {
            _webdriver.Close();
        }
        [Fact]
        public void CheckTitle()
        {
            _webdriver.Url = "https://test.webmx.ru/";
            var result = "Сервис заметок";
            Thread.Sleep(5000);
            Assert.Equal(result, _webdriver.Title);
            _webdriver.Quit();

        }
        [Fact]
        public void CheckTabsRegistr()
        {
            _webdriver.Url = "https://test.webmx.ru/";
            var result = "//*[@id=\"authSection\"]/div//*[@id=\"registerTab\"]";
            IWebElement login = _webdriver.FindElement(By.XPath(result));
            Thread.Sleep(3000);
            login.Click();
            Thread.Sleep(5000);
            //Assert.Equal("Регистрация", login.Text);
            _webdriver.Quit();
        }
        [Fact]
        public void CheckButtonReg()
        {
            _webdriver.Url = "https://test.webmx.ru/";
            var result = "//*[@id=\"authSection\"]/div//*[@id=\"registerTab\"]";
            IWebElement login = _webdriver.FindElement(By.XPath(result));
            Thread.Sleep(3000);
            login.Click();
            Thread.Sleep(5000);
            var reg = "//*[@id=\"authForm\"]//*[@id=\"authSubmit\"]";
            IWebElement regbtn = _webdriver.FindElement(By.XPath(reg));
            Thread.Sleep(3000);
            regbtn.Click();
            Thread.Sleep(5000);
            //Assert.Equal("Регистрация", login.Text);
            _webdriver.Quit();
        }
        [Fact]
        public void CheckButtonAut()
        {
            _webdriver.Url = "https://test.webmx.ru/";
            var reg = "//*[@id=\"authForm\"]//*[@id=\"authSubmit\"]";
            IWebElement regbtn = _webdriver.FindElement(By.XPath(reg));
            Thread.Sleep(3000);
            regbtn.Click();
            Thread.Sleep(5000);
            //Assert.Equal("Регистрация", login.Text);
            _webdriver.Quit();
        }
        [Fact]
        public void CheckMesseges()
        {
            _webdriver.Url = "https://test.webmx.ru/";
            var reg = "//*[@id=\"authSubmit\"]";
             Thread.Sleep(3000);
            IWebElement inputUser = _webdriver.FindElement(By.Id("authUsername"));
            IWebElement inputPass = _webdriver.FindElement(By.Id("authPassword"));
            inputUser.SendKeys("user23");
            inputPass.SendKeys("passsss12");
            IWebElement regbtn = _webdriver.FindElement(By.Id("authSubmit"));
            Thread.Sleep(3000);
            regbtn.Click();  
            IWebElement msgBox = _webdriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            Assert.Equal("Неверный логин или пароль.", msgBox.Text);
            _webdriver.Quit();


        }

        [Fact]
        public void CheckMess()
        {
            _webdriver.Url = "https://test.webmx.ru/";
            var result = "//*[@id=\"message\"]//*[@id=\"message\"]/span";
            IWebElement login = _webdriver.FindElement(By.XPath(result));
            Thread.Sleep(3000);
            login.Click();
            Thread.Sleep(5000);
            Assert.Equal("Неверный логин или пароль.", login.Text);
            _webdriver.Quit();
        }
    }
    
}