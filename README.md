[README.md](https://github.com/user-attachments/files/36619012/README.md)
# AutoService - Sistema de alquiler de vehículos

Aplicación de consola desarrollada en **C#** para gestionar vehículos, clientes y alquileres de un negocio de renta de autos. Los datos se guardan en una base de datos **SQLite** y se acceden con **Entity Framework Core**. La interfaz se construye con **Spectre.Console**.

El proyecto está organizado en **capas** (Screen, Services, Repositories, Connection y Models) y usa **inyección de dependencias por constructor**.

## Funcionalidades

Para cada una de las tres entidades (Vehículos, Clientes y Alquileres):

- Listar todos los registros en una tabla.
- Registrar un nuevo elemento.
- Actualizar todos los campos de un elemento existente.
- Eliminar un elemento existente (con confirmación).
- Cancelar la selección en cualquier momento.

Reglas que controla el sistema:

- La licencia de un cliente es única.
- El precio de un alquiler no puede ser negativo.
- No se puede eliminar un cliente o un vehículo que tenga alquileres registrados.
- Un alquiler sin fecha de fin se muestra como "En curso".

## Tecnologías utilizadas

| Tecnología | Uso |
|---|---|
| C# / .NET 10 | Lenguaje y plataforma |
| Entity Framework Core 10 (`Microsoft.EntityFrameworkCore.Sqlite`) | Acceso a datos (ORM) |
| SQLite | Base de datos (un solo archivo, `autoservice.db`) |
| Spectre.Console | Interfaz de usuario en consola |

## Modelo de datos

```mermaid
erDiagram
    CLIENTES ||--o{ ALQUILER : realiza
    AUTO ||--o{ ALQUILER : "es alquilado en"

    CLIENTES {
        int Id PK
        string Nombre
        string Licencia UK
        string Telefono
    }
    AUTO {
        int Id PK
        string Marca
        string Description
    }
    ALQUILER {
        int Id PK
        int ClienteId FK
        int AutoId FK
        string FechaInicio
        string FechaFin
        double Precio
    }
```

## Arquitectura

```
proyecto5/
├── Program.cs              Punto de entrada: arma las capas y arranca la pantalla
├── Models/                 Auto, Cliente, Alquiler (clases de datos)
├── Connection/
│   ├── AppDbContext.cs     Define las tablas y sus restricciones (EF Core)
│   └── Database.cs         Crea los contextos y carga los datos de prueba
├── Repositories/           Acceso a datos (un repositorio por tabla)
├── Services/               Capa intermedia entre la pantalla y los repositorios
└── Screen/                 Menús y formularios con Spectre.Console
```

Flujo de una operación:

```
Screen -> Services -> Repositories -> Connection (AppDbContext) -> SQLite
```

## Instrucciones para ejecutar

### Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download) o superior.

### Pasos

```bash
# 1. Clonar el repositorio
git clone <URL-DEL-REPOSITORIO>
cd <carpeta-del-proyecto>

# 2. Restaurar paquetes y compilar
dotnet build

# 3. Ejecutar
dotnet run
```

### Base de datos

No hace falta crear nada a mano. La primera vez que se ejecuta, el programa crea el archivo `autoservice.db`, genera las tablas y carga datos de prueba (5 clientes, 5 vehículos y 6 alquileres).

Para volver al estado inicial, cierra la aplicación, borra el archivo `autoservice.db` y vuelve a ejecutar.

## Uso

El menú principal tiene tres secciones: **Vehículos**, **Clientes** y **Alquileres**. Cada una abre un submenú con **Listar**, **Registrar**, **Actualizar**, **Eliminar** y **Volver**. Se navega con las flechas del teclado y se selecciona con Enter.

## Autor

- Nombre: Daniel Stephano Garrido Pache
- Matrícula: LR-2025-03708
- Asignatura: Lenguaje de Programación II
