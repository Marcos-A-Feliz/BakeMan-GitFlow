# BakeMan – Sistema de control de producción e inventario para panadería

Aplicación de consola en **C# / .NET 9** con **Entity Framework Core** para gestionar productos, ingredientes, recetas, producción diaria y ventas de una panadería.

Este repositorio se usa para la **Tarea 3 de Programación III (ITLA)**: práctica de Git y Git Flow. En esta fase de prueba la base de datos es **SQLite local** (antes usaba SQL Server LocalDB).

## Requisitos

- [.NET SDK 9](https://dotnet.microsoft.com/download/dotnet/9.0)
- Git

No hace falta instalar ningún motor de base de datos: SQLite crea el archivo `bakeman.db` automáticamente.

## Cómo ejecutar

```bash
cd BakerySystemControl
dotnet build
dotnet run --project BakeryControlSystem.ConsoleApp
```

Al iniciar, la aplicación aplica las migraciones, crea `bakeman.db` y carga datos de ejemplo (5 ingredientes y 3 productos) si las tablas están vacías.

Si solo tienes instalado un runtime más nuevo que .NET 9, puedes permitir que la aplicación lo use con la variable de entorno `DOTNET_ROLL_FORWARD=LatestMajor`.

## Menú principal

| Opción | Módulo |
|---|---|
| 1 | Gestión de productos |
| 2 | Gestión de ingredientes (ver, crear, eliminar, stock bajo, actualizar) |
| 3 | Gestión de recetas |
| 4 | Producción diaria |
| 5 | Gestión de ventas |
| 6 | Información del sistema |

## Estructura de la solución

| Proyecto | Responsabilidad |
|---|---|
| `BakeryControlSystem.ConsoleApp` | Punto de entrada y menú principal |
| `BakeryControlSystem.Data` | `DbContext`, migraciones y repositorios |
| `BakeryControlSystem.Domain` | Entidades del dominio |
| `BakeryControlSystem.Helpers` | Pantallas de consola de cada módulo |

## Flujo de trabajo (Git Flow)

Ramas permanentes: `main`, `qa` y `dev`. Cada cambio se desarrolla en una rama `feature/` o `hotfix/`, y genera tres Pull Requests: hacia `dev`, hacia `qa` y hacia `main`. Los PRs se integran siempre con *merge commit*.

| Rama | Cambio | PRs |
|---|---|---|
| `feature/sqlite-local-database` | Migración de SQL Server a SQLite local | 01, 02, 03 |
| `feature/seed-initial-data` | Datos iniciales de ejemplo | 04, 05, 06 |
| `hotfix/fix-low-stock-sqlite` | Corrección del ordenamiento de stock bajo en SQLite | 07, 08, 09 |
| `feature/ingredient-update` | Opción para actualizar ingredientes | 10, 11, 12 |
| `feature/readme-setup-guide` | Este README | 13, 14, 15 |
