# Wellness Hub

Sistema web de gestión para el cliente ESCATH. Proyecto del curso Diseño y desarrollo de sistemas (Universidad Fidélitas), construido con ASP.NET Core MVC (.NET 8), Entity Framework Core, SQL Server y ASP.NET Identity.

## Requisitos

- .NET 8 SDK
- SQL Server o SQL Server LocalDB
- Visual Studio 2022 o Visual Studio Code

## Cómo ejecutar el proyecto

1. Clonar o descomprimir el repositorio.
2. Revisar la cadena de conexión `DefaultConnection` en `ProyectoAnalisisyModelado/appsettings.json`. Por defecto apunta a LocalDB (base `ProyectoAnalisisYModelado`). Si se usa otra base de datos, ajustar el valor en cada máquina.
3. Desde la carpeta `ProyectoAnalisisyModelado`, restaurar paquetes y aplicar las migraciones si la base está vacía:

   ```bash
   dotnet restore
   dotnet ef database update
   ```

4. Iniciar la aplicación:

   ```bash
   dotnet run --launch-profile https
   ```

   Por defecto queda disponible en `https://localhost:7191` (o `http://localhost:5028`). La pantalla de acceso está en `/Cuenta/Login`.

Al arrancar, la aplicación crea automáticamente los roles `Cliente`, `Administrador` y `Colaborador` si no existen.

## Usuarios de prueba

Al correr el proyecto, iniciar sesión con las siguientes cuentas según el rol que se quiera revisar:

| Rol | Correo | Contraseña | Pantalla de destino |
|---|---|---|---|
| Administrador | mernandec@gmail.com | Test123 | Panel de administración |
| Cliente | prueba@gmail.com | prUeba123* | Panel del cliente |
| Instructor (Colaborador) | colaborador1@gmail.com | Colaborador12345* | Panel del colaborador |

Las contraseñas distinguen entre mayúsculas y minúsculas. La política de contraseñas del sistema exige al menos 6 caracteres, una mayúscula, una minúscula y un dígito.

### Si las cuentas no existen en la base de datos

Estas cuentas deben estar creadas en la base de datos a la que apunta la cadena de conexión. Si se trabaja con una base nueva, se pueden crear así:

- **Administrador:** definir `BootstrapAdmin:Email` y `BootstrapAdmin:Password` en la configuración (preferiblemente con user-secrets) antes de iniciar la aplicación; se crea y se le asigna el rol `Administrador` al arrancar.

  ```bash
  dotnet user-secrets init
  dotnet user-secrets set "BootstrapAdmin:Email" "mernandec@gmail.com"
  dotnet user-secrets set "BootstrapAdmin:Password" "Test123"
  ```

- **Cliente:** registrarse desde `/Cuenta/Registro` con el correo y la contraseña de la tabla.
- **Instructor:** iniciar sesión como administrador y crear la cuenta desde la sección Colaboradores del panel de administración.

## Estructura del proyecto

- `Controllers/`: controladores de Admin, Cliente, Colaborador, Cuenta y Home.
- `Models/` y `Data/`: entidades y `AppDbContext` (Entity Framework Core + Identity).
- `ViewModel/`: modelos de las vistas (login, registro, perfil, colaboradores).
- `Infrastructure/`: inicialización de roles y administrador inicial.
- `Views/`: vistas Razor por módulo.
- `Migrations/`: migraciones de la base de datos.

## Nota de seguridad

Las credenciales de este archivo son solo para pruebas en el entorno de desarrollo y revisión académica. No deben usarse en un entorno de producción.
