# User Management API

API REST desarrollada en **ASP.NET Core (.NET 8)** para la gestión de
usuarios, utilizando **PostgreSQL**, **Stored Procedures**, y buenas
prácticas de arquitectura en capas.

## 🏗 Arquitectura

El proyecto sigue una arquitectura limpia por capas:

    API → Application → Infrastructure → Database

### Capas

-   **API**: Controllers, Swagger, configuración.
-   **Application**: Interfaces, servicios, lógica de negocio.
-   **Domain**: Entidades de dominio.
-   **Infrastructure**: Acceso a datos, repositorios, conexión a BD.
-   **Database**: Scripts SQL (DDL, seeds y stored procedures).

## 🛠 Tecnologías utilizadas

-   ASP.NET Core 8
-   PostgreSQL
-   Dapper
-   Npgsql
-   FluentValidation
-   Swagger (OpenAPI)

## 📂 Estructura del repositorio

    /database
     ├── 01_create_tables.sql
     ├── 02_seed_data.sql
     └── 03_stored_procedures.sql

    /src
     ├── UserManagement.Api
     ├── UserManagement.Application
     ├── UserManagement.Domain
     └── UserManagement.Infrastructure

## 🗄 Base de datos

### Crear la base de datos

``` sql
CREATE DATABASE user_management_db;
```

Ejecutar los scripts en el siguiente orden:

1.  `01_create_tables.sql`
2.  `02_seed_data.sql`
3.  `03_stored_procedures.sql`

## ⚙ Configuración

Editar el archivo `appsettings.json`:

``` json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=user_management_db;Username=postgres;Password=tu_password"
  }
}
```

## ▶ Ejecutar la aplicación

Desde la raíz del proyecto:

``` bash
dotnet restore
dotnet build
dotnet run --project src/UserManagement.Api
```

## 📘 Swagger

Una vez ejecutada la aplicación, acceder a:

    https://localhost:{puerto}/swagger

Swagger permite probar el endpoint de creación de usuarios directamente.

## 📌 Endpoint principal

### Crear usuario

**POST** `/api/users`

#### Request

``` json
{
  "name": "Marlon Cardona",
  "phone": "3001234567",
  "address": "Calle 10 #20-30",
  "countryId": 1,
  "departmentId": 1,
  "municipalityId": 1
}
```

#### Response

``` json
{
  "success": true,
  "message": "User created successfully"
}
```

## ✅ Validaciones

-   Campos obligatorios
-   Formato de teléfono
-   Validación jerárquica País → Departamento → Municipio
-   Validaciones de negocio implementadas en Stored Procedures

## 🧠 Decisiones técnicas

-   Uso de **Stored Procedures** para cumplir requerimientos y
    centralizar reglas de negocio.
-   **Dapper** como micro ORM para mayor control y rendimiento.
-   Separación de responsabilidades por capas.
-   Inyección de dependencias para facilitar testing y mantenimiento.
-   Swagger para documentación y pruebas.

## 👤 Autor

**Marlon Cardona**\
Prueba técnica -- Backend .NET
