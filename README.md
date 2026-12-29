# FitLab

FitLab es un sistema de gestión para gimnasios. Permite administrar:

- **Clientes**: alta, consulta por ID, listado y búsqueda por nombre.
- **Membresías**: mensual, trimestral y anual, con tarifa según el tipo de cliente.
- **Pagos**: registro de pagos, cálculo del monto y total de ingresos por mes.
- **Asistencias y sesiones**: registro de asistencia del cliente y control de sesiones abiertas/cerradas.
- **Semáforo de pago**: clasificación de cada membresía en verde, amarillo o rojo según su vencimiento.
- **Cobranza por WhatsApp**: lista de clientes por cobrar con enlace directo a WhatsApp.
- **Panel del dueño**: resumen de ingresos del mes, clientes, activos, por vencer, vencidos, personas dentro ahora y asistencias del día.
- **Usuarios y autenticación**: login con JWT y roles `Dueno` y `Recepcion`.

La solución usa .NET 8, ASP.NET Core Web API, Entity Framework Core con SQLite y Swagger.

## Arquitectura

El código está separado en proyectos hermanos con dependencias en una sola dirección:

```
FitLab.Core            (entidades, enums, excepciones e interfaces; no depende de nada)
   ^          ^          ^
   |          |          |
FitLab.Negocio   FitLab.Infraestructura
   ^                 ^
   |                 |
   +----- FitLab.Api +-----   (referencia a Core, Negocio e Infraestructura)
```

- **FitLab.Core**: entidades, enums, excepciones e interfaces de repositorio/unidad de trabajo. No referencia ningún otro proyecto.
- **FitLab.Negocio**: servicios y reglas de negocio. Referencia únicamente a **Core**; no usa EF ni Infraestructura.
- **FitLab.Infraestructura**: EF Core, SQLite, configuración Fluent API, repositorios, migraciones y `FitLabDbContext`. Referencia únicamente a **Core**.
- **FitLab.Api**: controladores, DTOs, JWT, middleware de errores y `Program.cs`. Referencia a **Core**, **Negocio** e **Infraestructura** (esta última solo para registrar dependencias).
- **FitLab.Tests**: pruebas unitarias de Core y Negocio. Referencia a **Core** y **Negocio**.

## Cómo correrlo

Requisitos: .NET 8 SDK y la herramienta `dotnet-ef` para crear migraciones.

Las claves y credenciales no se guardan en el repositorio: se leen de `user-secrets` (o variables de entorno). Configura las siguientes claves para el proyecto `FitLab.Api`:

```powershell
dotnet user-secrets set "Jwt:Clave" "<clave-secreta-larga>" --project FitLab.Api
dotnet user-secrets set "Admin:Usuario" "<usuario-dueno>" --project FitLab.Api
dotnet user-secrets set "Admin:Clave" "<clave-del-dueno>" --project FitLab.Api
```

- `Jwt:Clave` es obligatoria; si falta, la API no inicia.
- Si `Admin:Usuario` y `Admin:Clave` están definidas y todavía no hay usuarios en la base de datos, al arrancar se crea el usuario dueño inicial.
- Al arrancar también se aplican automáticamente las migraciones pendientes sobre la base SQLite configurada en `ConnectionStrings:FitLab` (`Data Source=fitlab.db`).

Ejecutar la API:

```powershell
dotnet run --project FitLab.Api
```

En entorno de desarrollo, Swagger está disponible en `/swagger` (por ejemplo `http://localhost:5169/swagger`). Desde Swagger se puede autorizar con el token JWT usando el botón **Authorize**.

## Cómo crear migraciones

Con `dotnet-ef` instalado:

```powershell
dotnet ef migrations add Nombre --project FitLab.Infraestructura --startup-project FitLab.Api
```

Las migraciones se generan en `FitLab.Infraestructura/Migrations` y se aplican al arrancar la API.

## Endpoints

Por defecto todos los endpoints requieren un token JWT válido (`Authorization: Bearer <token>`), excepto `POST /api/auth/login`. Los endpoints marcados como **Dueno** además exigen el rol `Dueno`.

| Método | Ruta | Descripción | Acceso |
| --- | --- | --- | --- |
| POST | `/api/auth/login` | Valida usuario y clave, devuelve el token JWT | Anónimo |
| POST | `/api/Clientes` | Registra un cliente con su membresía inicial | Autenticado |
| GET | `/api/Clientes` | Lista todos los clientes | Autenticado |
| GET | `/api/Clientes/buscar?texto=...` | Busca clientes por nombre (texto mínimo de 2 caracteres) | Autenticado |
| GET | `/api/Clientes/{id}` | Obtiene un cliente por ID | Autenticado |
| GET | `/api/Membresias/activas` | Lista las membresías vigentes | Autenticado |
| GET | `/api/Membresias/{id}` | Obtiene una membresía por ID | Autenticado |
| POST | `/api/Pagos` | Registra el pago de una membresía | Autenticado |
| GET | `/api/Pagos/ingresos?anio=2026&mes=12` | Total de ingresos de un mes y año | Dueno |
| POST | `/api/Asistencias` | Registra la asistencia de un cliente y abre una sesión | Autenticado |
| GET | `/api/Asistencias?clienteId=...` | Lista asistencias; si se indica `clienteId`, filtra por cliente | Autenticado |
| GET | `/api/Sesiones/activas` | Lista las sesiones abiertas | Autenticado |
| POST | `/api/Sesiones/{clienteId}/cerrar` | Cierra la sesión abierta del cliente | Autenticado |
| GET | `/api/Cobranza` | Lista clientes por cobrar con su enlace de WhatsApp | Autenticado |
| GET | `/api/panel/resumen` | Resumen general para el panel del dueño | Dueno |

Los errores se devuelven en JSON con el formato `{ "error": "mensaje" }`: 404 para recursos no encontrados, 400 para reglas de negocio incumplidas, 401 para credenciales/autenticación y 500 para errores no controlados.

## Reglas de negocio

### Tarifas

| Tipo de membresía | Tarifa base | Duración al pagar |
| --- | --- | --- |
| Mensual | 1500 | 1 mes |
| Trimestral | 4000 | 3 meses |
| Anual | 14000 | 1 año |

La tarifa final de la membresía se calcula como `tarifa base - (tarifa base * descuento)`.

### Descuentos por tipo de cliente

| Tipo de cliente | Descuento | Efecto en la tarifa |
| --- | --- | --- |
| Regular | 0% | Paga la tarifa base |
| Estudiante | 15% | Paga 85% de la tarifa base |
| Premium | -25% (recargo) | Paga 125% de la tarifa base |

El descuento se toma del tipo de cliente al crear la membresía y se guarda en ella.

### Regla de pago

- **Primer pago** (membresía inactiva): activa la membresía desde hoy.
- **Pago de una membresía vigente**: extiende el nuevo período desde la fecha de vencimiento actual.
- **Pago de una membresía vencida**: reinicia el período desde hoy.
- No se puede pagar una membresía con estado `Cancelada`.
- El monto pagado es la tarifa calculada de la membresía.

### Asistencia

- Solo se puede registrar asistencia si el cliente existe y su membresía está **vigente** (`Estado == Activo` y `fecha_vencimiento` posterior a ahora).
- Un cliente no puede tener dos sesiones abiertas a la vez.
- Registrar una asistencia crea la asistencia y abre una sesión nueva para el cliente.

### Semáforo de pago

| Color | Condición |
| --- | --- |
| Rojo | Membresía vencida, inactiva/cancelada o cliente sin membresía |
| Amarillo | Membresía vigente que vence en 3 días o menos |
| Verde | Membresía vigente que vence en más de 3 días |

La cobranza incluye a los clientes sin membresía o con semáforo distinto de verde, mostrando primero los rojos. El enlace de WhatsApp se genera solo si el cliente tiene teléfono registrado.
