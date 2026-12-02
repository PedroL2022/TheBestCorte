using NUnit.Framework;
using OpenQA.Selenium;
using TheBestCorte.Tests.Base;

namespace TheBestCorte.Tests.Tests;

public class EditarCitaTests : BaseTest
{
    [Test]
    public void HU04_CP10_Editar_CaminoFeliz_CambiarServicio()
    {
        IniciarSesion();
        string cliente = NombreUnico(15);
        CrearCita(cliente, "8095551234", "Corte", FechaUnica());

        ClicEnFila(cliente, "Editar");
        ElegirServicio("Corte + barba");
        GuardarYEsperar();

        Assert.That(EsperarTexto("Cita actualizada"), Is.True);
        var fila = FilasDeCliente(cliente)[0];
        Assert.That(fila.FindElement(By.XPath("./td[3]")).Text, Is.EqualTo("Corte + barba"));
    }

    [Test]
    public void HU04_CP11_Editar_Negativa_TelefonoInvalido()
    {
        IniciarSesion();
        string cliente = NombreUnico(15);
        CrearCita(cliente, "8095551234", "Corte", FechaUnica());

        ClicEnFila(cliente, "Editar");
        var telefono = driver.FindElement(By.Id("Telefono"));
        telefono.Clear();
        telefono.SendKeys("abc123");
        GuardarYEsperar();

        Assert.That(EsperarTexto("El teléfono debe tener 10 dígitos"), Is.True);
        Assert.That(driver.Url, Does.Contain("/Citas/Edit"));

        // El dato original no cambió
        driver.Navigate().GoToUrl(BaseUrl + "/Citas");
        var fila = FilasDeCliente(cliente)[0];
        Assert.That(fila.FindElement(By.XPath("./td[2]")).Text, Is.EqualTo("8095551234"));
    }

    [Test]
    public void HU04_CP12_Editar_Limites_Notas200y201()
    {
        IniciarSesion();
        string cliente = NombreUnico(15);
        CrearCita(cliente, "8095551234", "Corte", FechaUnica());

        // 200 caracteres: se guarda
        ClicEnFila(cliente, "Editar");
        var notas = driver.FindElement(By.Id("Notas"));
        notas.Clear();
        notas.SendKeys(new string('N', 200));
        GuardarYEsperar();
        Assert.That(EsperarTexto("Cita actualizada"), Is.True);

        // 201 caracteres: no se guarda (se asigna por JS para saltar el recorte del navegador)
        string notas201 = new string('N', 201);
        Assert.That(notas201.Length, Is.EqualTo(201));

        ClicEnFila(cliente, "Editar");
        ((IJavaScriptExecutor)driver).ExecuteScript(
            "arguments[0].value = arguments[1];",
            driver.FindElement(By.Id("Notas")), notas201);
        GuardarYEsperar();

        Assert.That(EsperarTexto("Máximo 200 caracteres"), Is.True);
        Assert.That(driver.Url, Does.Contain("/Citas/Edit"));
    }
}