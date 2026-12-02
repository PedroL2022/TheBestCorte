using System.Globalization;
using AventStack.ExtentReports;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TheBestCorte.Tests.Helpers;

namespace TheBestCorte.Tests.Base;

public abstract class BaseTest
{
    protected const string BaseUrl = "http://localhost:5080";
    protected IWebDriver driver;
    protected ExtentTest test;

    [SetUp]
    public void AbrirNavegador()
    {
        test = ReportSetup.Extent.CreateTest(TestContext.CurrentContext.Test.Name);
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
    }

    [TearDown]
    public void CerrarNavegador()
    {
        if (driver == null) return;

        var nombre = TestContext.CurrentContext.Test.Name;
        var captura = ((ITakesScreenshot)driver).GetScreenshot();
        captura.SaveAsFile(Path.Combine(Rutas.Screenshots, nombre + ".png"));

        var base64 = captura.AsBase64EncodedString;
        if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Passed)
            test.Pass("Prueba exitosa").AddScreenCaptureFromBase64String(base64, nombre);
        else
            test.Fail(TestContext.CurrentContext.Result.Message ?? "Prueba fallida")
                .AddScreenCaptureFromBase64String(base64, nombre);

        driver.Quit();
        driver.Dispose();
    }

    // ---------- Esperas ----------

    // Reintenta la condición hasta que se cumpla o pase el tiempo.s
    protected bool Esperar(Func<bool> condicion, int segundos = 8)
    {
        var fin = DateTime.Now.AddSeconds(segundos);
        while (DateTime.Now < fin)
        {
            try { if (condicion()) return true; }
            catch (WebDriverException) { }
            Thread.Sleep(200);
        }
        return false;
    }

    protected bool EsperarTexto(string texto, int segundos = 8) =>
        Esperar(() => TextoPagina().Contains(texto), segundos);

    // ---------- Acciones reutilizables ----------

    protected void IniciarSesion(string correo = "admin@thebestcorte.com", string clave = "Admin123")
    {
        driver.Navigate().GoToUrl(BaseUrl + "/Account/Login");
        driver.FindElement(By.Id("Email")).SendKeys(correo);
        driver.FindElement(By.Id("Password")).SendKeys(clave);
        driver.FindElement(By.Id("btn-login")).Click();

        // Espera la respuesta del servidor: entra a Citas o muestra el error
        Esperar(() => driver.Url.Contains("/Citas")
            || driver.FindElements(By.CssSelector(".validation-summary-errors")).Count > 0);
    }

    protected void CrearCita(string cliente, string telefono, string servicio, DateTime fecha, string notas = "")
    {
        driver.Navigate().GoToUrl(BaseUrl + "/Citas/Create");
        driver.FindElement(By.Id("Cliente")).SendKeys(cliente);
        driver.FindElement(By.Id("Telefono")).SendKeys(telefono);
        ElegirServicio(servicio);
        EscribirFecha(fecha);
        if (!string.IsNullOrEmpty(notas))
            driver.FindElement(By.Id("Notas")).SendKeys(notas);
        GuardarYEsperar();
    }

    // Pulsa Guardar y espera a que salga del formulario o aparezca un error de validación
    protected void GuardarYEsperar()
    {
        driver.FindElement(By.Id("btn-guardar")).Click();
        Esperar(() =>
            (!driver.Url.Contains("/Citas/Create") && !driver.Url.Contains("/Citas/Edit"))
            || driver.FindElements(By.CssSelector(".field-validation-error")).Count > 0);
    }

    protected void ElegirServicio(string servicio) =>
        driver.FindElement(By.XPath($"//select[@id='Servicio']/option[normalize-space()='{servicio}']")).Click();

    // El campo datetime-local depende del idioma del navegador; se asigna por JavaScript
    protected void EscribirFecha(DateTime fecha)
    {
        var campo = driver.FindElement(By.Id("FechaHora"));
        ((IJavaScriptExecutor)driver).ExecuteScript(
            "arguments[0].value = arguments[1];", campo,
            fecha.ToString("yyyy-MM-dd'T'HH:mm", CultureInfo.InvariantCulture));
    }

    protected IReadOnlyList<IWebElement> FilasDeCliente(string cliente) =>
        driver.FindElements(By.XPath(
            $"//table[@id='tabla-citas']//tr[td[1][normalize-space()='{cliente}']]"));

    // Abre /Citas y pulsa "Editar" o "Eliminar" en la fila del cliente
    protected void ClicEnFila(string cliente, string enlace)
    {
        driver.Navigate().GoToUrl(BaseUrl + "/Citas");
        var boton = FilasDeCliente(cliente)[0].FindElement(By.LinkText(enlace));
        var js = (IJavaScriptExecutor)driver;

        js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", boton);
        try { boton.Click(); }
        catch (ElementClickInterceptedException) { js.ExecuteScript("arguments[0].click();", boton); }
    }

    protected string TextoPagina() => driver.FindElement(By.TagName("body")).Text;

    // ---------- Datos de prueba únicos ----------

    protected static DateTime FechaUnica() =>
        new DateTime(2030, 1, 1).AddMinutes(Random.Shared.Next(0, 5_000_000));

    protected static string NombreUnico(int largo)
    {
        string id = Guid.NewGuid().ToString("N").Substring(0, 8);
        return (id + new string('A', largo)).Substring(0, largo);
    }
}