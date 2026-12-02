
#Tarea 4: Pruebas Automatizadas con Selenium.

- **Nombre:** Pedro Julio Lantigua Martínez
- **Matrícula:** 2025-2022
- **Institución:** ITLA
- **Materia:** Programación III (profesor Kelyn Tejada)
- **Profesor** Kelyn Tejada

## Mi proyecto

TheBestCorte es una aplicación web para agendar citas en una barbería. Tiene inicio de sesión y un CRUD de citas (crear, ver, editar y eliminar). Está hecha en C# (ASP.NET Core MVC) con base de datos SQLite.

Las pruebas están escritas a mano con **Selenium WebDriver en C#** (NUnit). **No utilice para nada el Selenium IDE**.

## Cómo ejecutar la aplicación

Necesitas tener instalado el .NET 8 SDK.

1. Abre una terminal en la carpeta `TheBestCorte.Web`.
2. Escribe:
   ```bash
   dotnet run
   ```
3. Abre http://localhost:5080 en el navegador.

Usuario de prueba: `admin@thebestcorte.com` / `Admin123`

La base de datos se crea sola la primera vez.

## Cómo ejecutar las pruebas

Necesitas tener Google Chrome instalado.

1. Deja la aplicación corriendo (paso anterior).
2. Abre **otra** terminal en la carpeta principal del proyecto (donde está el archivo de la solución).
3. Escribe:
   ```bash
   dotnet test
   ```

Se abrirá Chrome solo y hará las 15 pruebas (3 por cada historia de usuario: camino feliz, negativa y de límites). Al terminar se generan el reporte y las capturas.

## Evidencias

- Reporte HTML: `reports/report.html` (descargar y abrir en el navegador)
- Capturas por prueba: carpeta `screenshots/`
- Tablero de Jira: https://grupo3relayhr.atlassian.net/jira/software/projects/PP/boards/36?filter=&groupBy=none&atlOrigin=eyJpIjoiYjlkZDVlMzA1YzIwNDExZWEyOGE1NTMyMDkxZGVmYjIiLCJwIjoiaiJ9
