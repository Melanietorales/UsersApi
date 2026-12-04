# Users API

API REST desarrollada con **.NET 10**, Entity Framework Core y SQLite.

El proyecto permite gestionar usuarios, sus direcciones y realizar operaciones de conversión de divisas.

## Requisitos

Para ejecutar el proyecto se necesita:

- .NET SDK 10.
- SQLite.
- Docker y Docker Compose (opcional).

## Cómo ejecutar el proyecto

Primero, clonar el repositorio:

```bash
git clone <repository-url>
cd UsersApi
```

Restaurar las dependencias:

```bash
dotnet restore
```

Ejecutar la API:

```bash
dotnet run --project UsersApi.Api
```

Al iniciar la aplicación, se aplican automáticamente las migraciones existentes y se crea la base de datos SQLite si todavía no existe.

## Ejecutar con Docker

Desde la raíz del repositorio:

```bash
docker compose up --build
```

Para detener los contenedores:

```bash
docker compose down
```

Agregué un volumen para conservar la base de datos SQLite entre ejecuciones.
La base de datos SQLite (UsersApi.Api/usersapi.db) está incluida en el repositorio con datos de prueba para facilitar la ejecución y revisión del proyecto.

## Base de datos y migraciones

La cadena de conexión se encuentra en `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=usersapi.db"
}
```

La base de datos se genera automáticamente al iniciar la aplicación.

En caso de necesitar agregar una nueva migración, ejecutar desde la raíz de la solución:

```bash
dotnet ef migrations add NombreDeLaMigracion --project UsersApi.Infrastructure --startup-project UsersApi.Api
```

Para aplicar las migraciones manualmente:

```bash
dotnet ef database update --project UsersApi.Infrastructure --startup-project UsersApi.Api
```

Las migraciones estan en:

```text
UsersApi.Infrastructure/Persistence/Migrations/
```

## Autenticación mediante API Key

Los endpoints tienen API Key que se envía en el header `X-API-KEY`.

Para las pruebas locales se creó la siguiente clave:

```text
temp123
```

Ejemplo de header:

```http
X-API-KEY: temp123
```

En Swagger, se puede ingresar la clave desde la opción de autorización.

## Swagger


```text
http://localhost:5292/swagger
```
O en caso de levantar la app con docker:
```text
http://localhost:8080/swagger
```

## Funcionalidades implementadas

### Usuarios
- Listar usuarios, con opción de filtrar por estado activo.
- Consultar un usuario por ID.
- Crear usuarios.
- Actualizar usuarios.
- Eliminar usuarios.
- Crear usuarios de forma masiva, con validación individual y el procesamiento concurrente.

### Direcciones
- Listar las direcciones de un usuario.
- Consultar una dirección por ID.
- Crear direcciones.
- Actualizar direcciones.
- Eliminar direcciones.

### Monedas
- Listar las monedas disponibles.
- Registrar nuevas monedas, validando los campos obligatorios y que el código no esté duplicado.
- Convertir importes entre monedas utilizando sus tasas respecto a la moneda base.

### Validaciones y manejo de errores
- Validaciones de entrada mediante FluentValidation.
- Manejo centralizado de excepciones.

## Datos de prueba

Dentro de `sample-data/` está un archivo JSON de ejemplo para probar la creación masiva de usuarios:

```text
sample-data/bulk_users_test.json
```


## Estructura del proyecto

La solución está organizada en cuatro proyectos:

- **UsersApi.Api:** Tiene los endpoints, DTOs, handlers y configuración de la API.
- **UsersApi.Application:** Tiene los casos de uso, comandos, consultas, validaciones y puertos.
- **UsersApi.Domain:** Tiene las entidades y reglas del dominio.
- **UsersApi.Infrastructure:** Tiene los repositorios, adapters y configuración de persistencia.

El proyecto está desarrollado con una arquitectura por capas, tomando como referencia los principios de Clean Architecture y Arquitectura Hexagonal.