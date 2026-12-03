using OpenQA.Selenium;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SmartPlant.SeleniumTests
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestApiError()
        {
            using var driver = new ChromeDriver();

            driver.Navigate().GoToUrl("http://localhost:5252/index.html");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            var js = (IJavaScriptExecutor)driver;

            // Simulerer manglende API-forbindelse
            js.ExecuteScript(
                "window.originalFetch = window.fetch;" +
                "window.fetch = function() {" +
                "return Promise.reject(new Error('API fejl'));" +
                "};");

            // Kontrollerer at fejlbeskeden vises
            wait.Until(d =>
                d.FindElement(By.Id("apiError")).Text
                    .Contains("Ingen forbindelse"));

            Assert.IsTrue(
                driver.FindElement(By.Id("apiError")).Displayed);

            // Genetablerer forbindelsen
            js.ExecuteScript("window.fetch = window.originalFetch;");

            // Kontrollerer at fejlbeskeden fjernes automatisk
            wait.Until(d =>
                d.FindElement(By.Id("apiError")).Text == "");

            Assert.AreEqual("",
                driver.FindElement(By.Id("apiError")).Text);
        }

        [TestMethod]
        public void TestSensorError()
        {
            using var driver = new ChromeDriver();

            driver.Navigate().GoToUrl("http://localhost:5252/index.html");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            var js = (IJavaScriptExecutor)driver;

            // Simulerer manglende sensorforbindelse
            js.ExecuteScript(
                "window.originalFetch = window.fetch;" +
                "window.sensorConnected = false;" +
                "window.fetch = function(url, options) {" +
                "if (url === '/api/SensorData/status') {" +
                "return Promise.resolve(new Response(" +
                "JSON.stringify({isConnected: window.sensorConnected})));" +
                "}" +
                "return window.originalFetch(url, options);" +
                "};");

            // Kontrollerer at fejlbeskeden vises
            wait.Until(d =>
                d.FindElement(By.Id("sensorError")).Text
                    .Contains("Ingen forbindelse til Raspberry Pi"));

            Assert.IsTrue(
                driver.FindElement(By.Id("sensorError")).Displayed);

            // Simulerer at forbindelsen genetableres
            js.ExecuteScript("window.sensorConnected = true;");

            // Kontrollerer at fejlbeskeden fjernes automatisk
            wait.Until(d =>
                d.FindElement(By.Id("sensorError")).Text == "");

            Assert.AreEqual("",
                driver.FindElement(By.Id("sensorError")).Text);

            // Simulerer at forbindelsen mistes igen
            js.ExecuteScript("window.sensorConnected = false;");

            wait.Until(d =>
                d.FindElement(By.Id("sensorError")).Text
                    .Contains("Ingen forbindelse til Raspberry Pi"));

            Assert.IsTrue(
                driver.FindElement(By.Id("sensorError")).Displayed);
        }
    }
}