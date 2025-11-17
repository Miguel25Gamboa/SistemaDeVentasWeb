# Sistema de Ventas Web

## Descripción

**Sistema de Ventas Web** es una aplicación de gestión de ventas en línea, construida con **ASP.NET MVC** y **Entity Framework**, diseñada para facilitar el manejo de usuarios, productos, ventas y clientes. Está diseñada con una arquitectura limpia, siguiendo los principios de **SOLID**, y aplicando patrones de diseño como **Repository**, **Unit of Work**, y **Service Layer**.


## Desarrolladores

Este proyecto ha sido desarrollado por los siguientes mienbros de equipo:
- **Miguel Angel Gamboa**
- **Santiago Ortiz Villa**
- **Esteban Espinosa**


## Estructura del Proyecto

El proyecto sigue las buenas prácticas de **SOLID** y utiliza los siguientes **5 patrones de diseño** implementados en su arquitectura:

### 1. **Patrón MVC (Modelo-Vista-Controlador)**:
   - Separa la lógica de negocio (Modelo), la interfaz de usuario (Vista) y la lógica de control (Controlador). Esto facilita el mantenimiento y la escalabilidad del proyecto.

### 2. **Patrón Repository**:
   - Se utiliza para abstraer el acceso a los datos y permitir que las consultas a la base de datos se realicen a través de interfaces que delegan la responsabilidad de la manipulación de datos a clases específicas de repositorios.

### 3. **Patrón Unit of Work**:
   - Coordina el trabajo de varios repositorios para asegurar que las transacciones sean coherentes y se gestionen en una unidad atómica. Es útil cuando trabajamos con múltiples repositorios y queremos garantizar que las operaciones en la base de datos sean consistentes.

### 4. **Patrón Service Layer**:
   - Aísla la lógica de negocio del resto de la aplicación, proporcionándole una capa intermedia entre los controladores y los repositorios. Esta capa facilita la reutilización de la lógica y mejora la organización del código.

### 5. **Patrón Dependency Injection (DI)**:
   - Se implementa mediante el uso de un **ServiceLocator** para inyectar las dependencias necesarias en los controladores, servicios y repositorios, facilitando la escalabilidad y la prueba de unidades.

## Principios SOLID Aplicados

Este proyecto sigue los **principios SOLID** para garantizar un código más limpio, mantenible y escalable:

1. **S - Single Responsibility Principle (SRP)**:
   - Cada clase tiene una única responsabilidad. Los controladores gestionan las solicitudes HTTP, los servicios contienen la lógica de negocio, y los repositorios gestionan el acceso a los datos.

2. **O - Open/Closed Principle (OCP)**:
   - El sistema está diseñado para ser **abierto** a la extensión pero **cerrado** a la modificación. Se agregan nuevas funcionalidades mediante la extensión de clases existentes y la implementación de interfaces, sin modificar el código existente.

3. **L - Liskov Substitution Principle (LSP)**:
   - Las clases derivadas son totalmente intercambiables por sus clases base sin romper el comportamiento del sistema. Por ejemplo, los servicios y repositorios implementan interfaces que garantizan una estructura común.

4. **I - Interface Segregation Principle (ISP)**:
   - Las interfaces están segmentadas en funcionalidades más pequeñas y específicas, lo que permite que los clientes no dependan de métodos que no usan.

5. **D - Dependency Inversion Principle (DIP)**:
   - El sistema depende de abstracciones (interfaces) en lugar de dependencias concretas. Esto facilita la sustitución y prueba de componentes del sistema.

## Flujo Principal y Alternativo

El sistema sigue un flujo principal con rutas y acciones bien definidas, y también contempla flujos alternativos para manejar casos especiales.

### Flujo Principal:

1. **Login de Usuario**:
   - El usuario ingresa sus credenciales.
   - Si el usuario es válido y se autentica correctamente, es redirigido a la página de inicio del sistema, donde podrá gestionar los productos, clientes y ventas.

2. **Gestión de Productos**:
   - El usuario puede crear, editar y eliminar productos. Estos productos están relacionados con las ventas que se realizarán en el sistema.

3. **Gestión de Ventas**:
   - Los usuarios pueden realizar ventas, seleccionar productos, registrar clientes y registrar el monto total.

### Flujos Alternativos:

1. **Usuario no Autenticado**:
   - Si el usuario intenta acceder a una página protegida sin haber iniciado sesión, se redirige automáticamente al formulario de login.

2. **Error al Crear un Usuario**:
   - Si ocurre un error durante la creación o actualización de un usuario (como un campo obligatorio vacío), se devuelve un mensaje de error indicando lo que salió mal.

## Organización de Carpetas

El proyecto sigue una estructura de carpetas clara y organizada.


## Cómo Ejecutarlo

### Requisitos

- **Visual Studio 2019 o superior** (para desarrollo y ejecución del proyecto).
- **SQL Server 2017 o superior** (para la base de datos).
- **.NET Framework 4.7 o superior**.

### Pasos para ejecutar el proyecto

1. **Clona el repositorio**:
    ```bash
    git clone https://github.com/tu_usuario/SistemaVentasWeb.git
    ```

2. **Abre el proyecto en Visual Studio**:
    - Navega a la carpeta del proyecto y abre el archivo `SistemaVentasWeb.sln` con Visual Studio.

3. **Conéctate a tu base de datos SQL Server**:
    - En Visual Studio, abre el archivo `Web.config`.
    - Asegúrate de que la cadena de conexión en el archivo `Web.config` apunte a tu base de datos SQL Server.
    - Si no tienes la base de datos configurada, puedes usar el archivo `SISTEMA_VENTASZS.sql` para crearla. Simplemente ejecuta el script en tu instancia de SQL Server.

4. **Ejecuta el proyecto**:
    - Una vez configurado, ejecuta el proyecto en Visual Studio presionando `F5` o haciendo clic en el botón de "Iniciar" para compilar y ejecutar la aplicación.
    - El navegador se abrirá automáticamente y podrás acceder al sistema de ventas.

5. **Configuración adicional**:
    - Si deseas agregar más datos, puedes hacerlo directamente desde la base de datos o mediante la interfaz web.
    - Asegúrate de que las tablas necesarias como `USUARIO`, `ROL`, `PRODUCTO`, `VENTA`, y `CLIENTE` estén creadas correctamente.





