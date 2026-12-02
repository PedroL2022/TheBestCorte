using NUnit.Framework;
using OpenQA.Selenium;
using TheBestCorte.Tests.Base;

namespace TheBestCorte.Tests.Tests;

public class EliminarCitaTests : BaseTest
{
    [Test]
    public void HU05_CP13_Eliminar_CaminoFeliz()
    {
        IniciarSesion();
        string cliente = NombreUnico(15);
        CrearCita(cliente, "8095551234", "Cejas", FechaUnica());

        ClicEnFila(cliente, "Eliminar");
        Assert.That(EsperarTexto(cliente), Is.True);   // pantalla de confirmación
        driver.FindElement(By.Id("btn-eliminar")).Click();

        Assert.That(EsperarTexto("Cita eliminada"), Is.True);
        Assert.That(FilasDeCliente(cliente), Is.Empty);
    }

    [Test]
    public void HU05_CP14_Eliminar_Negativa_Cancelar()
    {
        IniciarSesion();
        string cliente = NombreUnico(15);
        CrearCita(cliente, "8095551234", "Corte", FechaUnica());

        ClicEnFila(cliente, "Eliminar");
        driver.FindElement(By.LinkText("Cancelar")).Click();

        Assert.That(Esperar(() => driver.Url.EndsWith("/Citas")), Is.True);
        Assert.That(driver.FindElements(By.Id("mensaje")), Is.Empty);
        Assert.That(FilasDeCliente(cliente).Count, Is.EqualTo(1));
    }

    [Test]
    public void HU05_CP15_Eliminar_Limites_IdInexistente()
    {
        IniciarSesion();

        driver.Navigate().GoToUrl(BaseUrl + "/Citas/Delete/99999");

        Assert.That(driver.Url, Does.Contain("/Citas/Delete/99999"));
        Assert.That(driver.FindElements(By.Id("btn-eliminar")), Is.Empty);
        Assert.That(driver.FindElements(By.Id("tabla-citas")), Is.Empty);
    }
}