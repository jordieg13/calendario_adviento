# Calendario de Adviento 2026

Descomprime el proyecto y abre Calendario.csproj en Visual Studio con .NET 10 y la carga de trabajo ASP.NET y desarrollo web. Ejecuta con Ctrl+F5. Desde una terminal en la carpeta del proyecto también puedes usar dotnet run y abrir la dirección indicada.

Edita Privado/dia-01.txt hasta dia-24.txt. Para añadir la foto sorpresa coloca un JPEG con el mismo nombre de día en Privado, por ejemplo Privado/dia-01.jpg. Opcionalmente coloca una imagen distinta en wwwroot/portadas/dia-01.jpg como portada visible desde el principio.

Cada petición usa la fecha de Madrid del servidor. Las cartas anteriores siguen abiertas. La página se actualiza al navegar o recargar. El calendario no requiere contraseña: cualquiera con el enlace puede ver el contenido ya desbloqueado.

## Probar antes de diciembre
En PowerShell, desde la carpeta del proyecto, ejecuta:
```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:FechaDePrueba = "2026-12-01"
dotnet run --no-launch-profile
```
Abre /carta/1/abrir y /carta/2/abrir. Solo el primero revela el mensaje. Si añadiste la foto del día 1, /recuerdo/1 la muestra. Los parámetros de la URL no cambian la fecha. Para volver al reloj real detén el proceso con Ctrl+C y ejecuta Remove-Item Env:FechaDePrueba antes de volver a arrancar.

## Publicar gratis
Crea un repositorio privado de GitHub. Sube los archivos de esta carpeta con el Dockerfile y Calendario.csproj en la raíz. En Render crea un Web Service, conecta el repositorio y selecciona Docker y la instancia Free. Deja la configuración de producción del Dockerfile. El enlace HTTPS del servicio estará disponible tras el despliegue. Modifica el contenido en el repositorio y vuelve a desplegar para actualizarlo. Las fotos privadas forman parte del despliegue. Mantén privado el repositorio y concede a Render acceso solo al repositorio necesario.
