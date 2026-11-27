dotnet build — Compila la solución o el proyecto actual para detectar errores de sintaxis y tipos rápidamente.
dotnet run --project AeroTaller — Ejecuta la aplicación web desde la raíz de la solución (sin abrir el navegador automáticamente).
dotnet watch --project AeroTaller — Ejecuta la aplicación en modo observador: recarga automáticamente cada vez que guardás cambios en el código.   
dotnet run --project AeroTaller -- --OrigenDeDatos=Falso — Arranca la aplicación sobrescribiendo la configuración para usar la base en memoria (BaseFalsa) y comprobar que la inyección de dependencias no tiene errores
dotnet run --project AeroTaller -- "--ConnectionStrings:AeroTaller=Data Source=aerotaller.db;Mode=ReadOnly" — Arranca la app con la base en modo solo lectura para probar el manejo global de excepciones (UseExceptionHandler).



2. Creación de proyectos y paquetes NuGetdotnet 
--list-sdks — Muestra las versiones del SDK de .NET instaladas.   
dotnet new list — Lista todas las plantillas disponibles (mvc, webapi, console, etc.).
dotnet new mvc -o NombreProyecto — Crea un proyecto ASP.NET Core MVC.
dotnet new webapi --use-controllers -o NombreProyecto — Crea un proyecto Web API basado en controladores.   
dotnet add package NombrePaquete — Instala una dependencia NuGet en el proyecto (ej. Microsoft.Data.Sqlite, Serilog.AspNetCore, Swashbuckle.AspNetCore).   

ola funcionaakdjaskljdla