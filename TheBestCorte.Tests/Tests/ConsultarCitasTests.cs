using NUnit.Framework;
using OpenQA.Selenium;
using TheBestCorte.Tests.Base;

namespace TheBestCorte.Tests.Tests;

public class ConsultarCitasTests : BaseTest
{
    [Test]
    public void HU03_CP07_Consultar_CaminoFeliz()
    {
        IniciarSesion();
        string cliente = NombreUnico(15);
        CrearCita(cliente, "8095559999", "Barba", FechaUnica(), "Nota de prueba");

        driver.Navigate().GoToUrl(BaseUrl + "/Citas");
        var fila = FilasDeCliente(cliente);

        Assert.That(fila.Count, Is.EqualTo(1));
        Assert.That(fila[0].FindElement(By.XPath("./td[2]")).Text, Is.EqualTo("8095559999"));
        Assert.That(fila[0].FindElement(By.XPath("./td[3]")).Text, Is.EqualTo("Barba"));
        Assert.That(fila[0].FindElement(By.XPath("./td[5]")).Text, Is.EqualTo("Nota de prueba"));
    }

    [Test]
    public void HU03_CP08_Consultar_Negativa_SinSesion()
    {
        driver.Navigate().GoToUrl(BaseUrl + "/Citas");

        Assert.That(driver.Url, Does.Contain("/Account/Login"));
        Assert.That(driver.FindElements(By.Id("tabla-citas")), Is.Empty);
    }

    [Test]
    public void HU03_CP09_Consultar_Limites_Cliente50EnTabla()
    {
        IniciarSesion();
        string cliente = NombreUnico(50);
        CrearCita(cliente, "8095551234", "Corte", FechaUnica(), "Prueba de límite");

        driver.Navigate().GoToUrl(BaseUrl + "/Citas");
        var fila = FilasDeCliente(cliente)[0];
        var nombre = fila.FindElement(By.CssSelector("td:nth-child(1) span"));
        var js = (IJavaScriptExecutor)driver;

        // El nombre completo está en la celda y disponible al pasar el cursor
        Assert.That(nombre.GetAttribute("textContent").Trim(), Is.EqualTo(cliente));
        Assert.That(nombre.GetAttribute("title"), Is.EqualTo(cliente));

        // Se muestra en una sola línea
        bool unaLinea = (bool)js.ExecuteScript(
            "var e = arguments[0]; return e.offsetHeight <= parseFloat(getComputedStyle(e).lineHeight) * 1.5;",
            nombre);
        Assert.That(unaLinea, Is.True, "El nombre ocupa más de una línea");

        // Botones visibles y habilitados
        var editar = fila.FindElement(By.LinkText("Editar"));
        var eliminar = fila.FindElement(By.LinkText("Eliminar"));
        Assert.That(editar.Displayed && editar.Enabled, Is.True);
        Assert.That(eliminar.Displayed && eliminar.Enabled, Is.True);

        // La página no tiene scroll horizontal
        bool desborde = (bool)js.ExecuteScript(
            "return document.documentElement.scrollWidth > document.documentElement.clientWidth;");
        Assert.That(desborde, Is.False, "La página tiene scroll horizontal");
    }
}