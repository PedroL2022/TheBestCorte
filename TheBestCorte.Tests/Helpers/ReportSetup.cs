using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;
using TheBestCorte.Tests.Helpers;

namespace TheBestCorte.Tests;

[SetUpFixture]
public class ReportSetup
{
    public static ExtentReports Extent { get; private set; }

    [OneTimeSetUp]
    public void Iniciar()
    {
        var spark = new ExtentSparkReporter(Path.Combine(Rutas.Reports, "report.html"));
        spark.Config.DocumentTitle = "TheBestCorte - Reporte de pruebas";
        spark.Config.ReportName = "Pruebas automatizadas con Selenium";
        Extent = new ExtentReports();
        Extent.AttachReporter(spark);
    }

    [OneTimeTearDown]
    public void Finalizar() => Extent.Flush();
}