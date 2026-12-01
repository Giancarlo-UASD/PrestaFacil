# PrestaFacil
Proyecto Final - Lenguajes de Programación 2026-2027

Aplicación de consola para la gestión de préstamos personales desarrollada con C# y .NET 8.

Permite administrar clientes, otorgar préstamos, generar cuotas, registrar pagos, controlar mora y consultar el estado de la cartera. Los datos se almacenan en una base de datos SQLite.

## Requisitos

- .NET 8 SDK
- Sistema operativo compatible con .NET y SQLite

## Ejecutar el proyecto

Desde la carpeta raíz del repositorio:

```powershell
cd PrestamosPersonales
dotnet run
```

La aplicación crea automáticamente el archivo `prestamos.db` y las tablas necesarias al iniciarse.

## Funcionalidades

### Clientes

- Registrar clientes
- Modificar datos
- Buscar por nombre
- Activar o desactivar clientes
- Validar cédula dominicana de 11 dígitos
- Impedir la desactivación de clientes con préstamos vigentes

### Préstamos

- Otorgar préstamos a clientes activos
- Definir monto, tasa anual y número de cuotas
- Elegir periodicidad semanal, quincenal o mensual
- Calcular cuotas mediante el sistema francés
- Consultar el detalle de cuotas y pagos
- Cancelar préstamos activos sin pagos

### Pagos y cartera

- Registrar pagos sin superar el saldo pendiente
- Aplicar pagos desde las cuotas más antiguas
- Calcular mora vencida
- Actualizar automáticamente los estados de préstamos y cuotas
- Filtrar préstamos por estado
- Mostrar totales cobrados y por cobrar

## Reglas principales

- La cédula debe tener exactamente 11 dígitos.
- El ingreso mensual debe ser mayor que cero.
- El monto del préstamo debe ser mayor que cero.
- La tasa anual debe estar entre `0` y `100`.
- El número de cuotas debe estar entre `1` y `120`.
- La cuota mensual equivalente no puede superar el 40 % del ingreso del cliente.
- Un cliente con préstamos en mora no puede recibir nuevos préstamos.
- Las cuotas vencidas reciben una mora única equivalente al 5 % de capital e interés.
- Un préstamo puede cancelarse únicamente si está activo y no tiene pagos.

## Estados

### Préstamos

- `Activo`: el préstamo está al día.
- `EnMora`: existe al menos una cuota vencida.
- `Pagado`: el saldo pendiente es cero.
- `Cancelado`: el préstamo fue cancelado antes de recibir pagos.

### Cuotas

- `Pendiente`: todavía no vence.
- `Vencida`: venció y no está pagada.
- `Pagada`: el saldo de la cuota es cero.

## Base de datos

La aplicación utiliza SQLite mediante el paquete `Microsoft.Data.Sqlite`.

Tablas principales:

- `Clientes`
- `Prestamos`
- `Cuotas`
- `Pagos`

La cadena de conexión predeterminada es `Data Source=prestamos.db`.

El repositorio tiene una base de datos con datos ficticios, prestamos.db. El programa crear una por defecto en la carpeta
bin que se crear al ejecutar la aplicación, más específicamente en la ruta ".\bin\Debug\net8.0-windows", por lo que se debe
sustituir esa base de datos crear (cuando la aplicacióne está cerrada) por la de pruebas para poder trabajar con los datos
de prueba o reiniciar.

## Arquitectura

El proyecto está organizado por responsabilidades:

```text
PrestamosPersonales/
├── Datos/
│   ├── BaseDatos.cs
│   ├── ClienteRepositorio.cs
│   └── PrestamoRepositorio.cs
├── Dominio/
│   ├── Cliente.cs
│   ├── Cuota.cs
│   ├── Estados.cs
│   ├── Pago.cs
│   ├── Periodicidad.cs
│   └── Prestamo.cs
├── Servicios/
│   └── PrestamoServicio.cs
└── Program.cs
```

- `Dominio`: entidades y reglas de negocio.
- `Datos`: acceso y persistencia en SQLite.
- `Servicios`: coordinación de operaciones y validaciones.
- `Program`: interfaz interactiva de consola.


