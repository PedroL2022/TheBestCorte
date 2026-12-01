using NUnit.Framework;
using OpenQA.Selenium;
using TheBestCorte.Tests.Base;

namespace TheBestCorte.Tests.Tests;

public class LoginTests : BaseTest
{
    [Test]
    public void HU01_CP01_Login_CaminoFeliz()
    {
        IniciarSesion();

        Assert.That(driver.Url, Does.Contain("/Citas"));
        Assert.That(driver.FindElement(By.Id("btn-logout")).Displayed, Is.True);
    }

    [Test]
    public void HU01_CP02_Login_Negativa()
    {
        IniciarSesion("admin@thebestcorte.com", "ClaveIncorrecta99");

        Assert.That(driver.Url, Does.Contain("/Account/Login"));
        var error = driver.FindElement(By.CssSelector(".validation-summary-errors"));
        Assert.That(error.Text, Does.Contain("Correo o contraseña incorrectos"));
        Assert.That(driver.FindElements(By.Id("btn-logout")), Is.Empty);
    }

    [Test]
    public void HU01_CP03_Login_Limites()
    {
        string correoLargo = new string('a', 247) + "@test.com";   // 256 caracteres
        string claveLarga = new string('b', 256);
        Assert.That(correoLargo.Length, Is.EqualTo(256));

        IniciarSesion(correoLargo, claveLarga);

        Assert.That(driver.Url, Does.Contain("/Account/Login"));
        Assert.That(driver.FindElements(By.Id("btn-logout")), Is.Empty);
        Assert.That(driver.FindElement(By.Id("btn-login")).Displayed, Is.True);
    }
}