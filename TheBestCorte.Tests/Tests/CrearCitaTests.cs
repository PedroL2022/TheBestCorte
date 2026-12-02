using NUnit.Framework;
using OpenQA.Selenium;
using TheBestCorte.Tests.Base;

namespace TheBestCorte.Tests.Tests;

public class CrearCitaTests : BaseTest
{
    [Test]
    public void HU02_CP04_CrearCita_CaminoFeliz()
    {
        IniciarSesion();
        string cliente = NombreUnico(20);

        CrearCita(cliente, "8095551234", "Corte", FechaUnica(), "Corte bajo a los lados");

        Assert.That(Esperar(() => driver.Url.EndsWith("/Citas")), Is.True, "No redirigió a la lista de citas");
        Assert.That(EsperarTexto("Cita creada"), Is.True);
        Assert.That(FilasDeCliente(cliente).Count, Is.EqualTo(1));
    }

    [Test]
    public void HU02_CP05_CrearCita_Negativa_CamposVacios()
    {
        IniciarSesion();
        driver.Navigate().GoToUrl(BaseUrl + "/Citas/Create");

        driver.FindElement(By.Id("btn-guardar")).Click();

        Assert.That(EsperarTexto("El nombre del cliente es obligatorio"), Is.True);
        Assert.That(driver.Url, Does.Contain("/Citas/Create"));
        string texto = TextoPagina();
        Assert.That(texto, Does.Contain("El teléfono es obligatorio"));
        Assert.That(texto, Does.Contain("Selecciona un servicio"));
        Assert.That(texto, Does.Contain("La fecha y hora son obligatorias"));
    }

    [Test]
    public void HU02_CP06_CrearCita_Limites_Cliente50y51()
    {
        IniciarSesion();

        // 50 caracteres: se guarda
        string c50 = NombreUnico(50);
        CrearCita(c50, "8095551234", "Corte", FechaUnica());
        Assert.That(EsperarTexto("Cita creada"), Is.True);
        Assert.That(FilasDeCliente(c50).Count, Is.EqualTo(1));

        // 51 caracteres: no se guarda
        string c51 = NombreUnico(51);
        Assert.That(c51.Length, Is.EqualTo(51));

        driver.Navigate().GoToUrl(BaseUrl + "/Citas/Create");
        var js = (IJavaScriptExecutor)driver;
        js.ExecuteScript("arguments[0].value = arguments[1];",
            driver.FindElement(By.Id("Cliente")), c51);   // por JS, sin el recorte del navegador
        driver.FindElement(By.Id("Telefono")).SendKeys("8095551235");
        ElegirServicio("Corte");
        EscribirFecha(FechaUnica());
        GuardarYEsperar();

        Assert.That(EsperarTexto("Máximo 50 caracteres"), Is.True);
        Assert.That(driver.Url, Does.Contain("/Citas/Create"));

        driver.Navigate().GoToUrl(BaseUrl + "/Citas");
        Assert.That(FilasDeCliente(c51), Is.Empty);
    }
}