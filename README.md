# Microservicios EBlumbit

Primera etapa de la separación del backend EBlumbit en microservicios.

Solo se implementan dos microservicios y una única operación de negocio:
**`CreateCompra`**.

| Microservicio | Responsabilidad | Tablas |
| --- | --- | --- |
| `InventoryService` | Sucursales, almacenes e inventario | `sucursales`, `almacenes`, `inventarios` |
| `ComprasService` | Proveedor, compra y detalle de compra | `proveedores`, `compras`, `detalle_compra` |

No se agregaron operaciones adicionales (listados, consultas, actualizaciones,
anulaciones, reportes ni CRUDs).

## Flujo de `CreateCompra`

1. `POST /api/compras` recibe la compra con su detalle.
2. `ComprasService` valida los datos y verifica que el proveedor exista.
3. `ComprasService` registra la compra y su detalle en su propia base de datos.
4. `ComprasService` llama a `InventoryService` (`POST /api/inventarios/entradas`)
   para incrementar el stock del producto en el almacén indicado.
5. Si el inventario no se actualiza, la transacción de compras se revierte.

Cada microservicio tiene su propia base de datos PostgreSQL.

## Estructura

```text
microservicios/
├── InventoryService/     # sucursales, almacenes e inventario
├── ComprasService/       # proveedores, compras y detalle_compra
├── docker/
│   └── postgres-init.sql
├── docker-compose.yml
└── Microservicios.slnx
```

## Puertos

| Servicio | URL |
| --- | --- |
| `InventoryService` | `http://localhost:5081` |
| `ComprasService` | `http://localhost:5082` |

## Base de datos

Valores por defecto en `appsettings.json`:

```text
Host=localhost;Port=5432;Database=inventory_db;Username=postgres;Password=123456
Host=localhost;Port=5432;Database=compras_db;Username=postgres;Password=123456
```

Para levantar PostgreSQL con ambas bases:

```bash
docker compose up -d
```

También se pueden crear manualmente:

```sql
CREATE DATABASE inventory_db;
CREATE DATABASE compras_db;
```

Las migraciones se aplican automáticamente al iniciar cada microservicio.

## Ejecutar

```bash
# Terminal 1
cd InventoryService
dotnet run

# Terminal 2
cd ComprasService
dotnet run
```

Variables de entorno útiles:

```bash
ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=inventory_db;Username=postgres;Password=123456"
InventoryService__BaseUrl="http://localhost:5081/"
```

## Datos iniciales

Para que `CreateCompra` pueda ejecutarse sin operaciones adicionales, las
migraciones incluyen datos mínimos:

- Sucursal `1`: `Sucursal Principal`
- Almacén `1`: `Almacen Principal`
- Proveedor `1`: `Proveedor Demo`

## Ejemplo de `CreateCompra`

```http
POST http://localhost:5082/api/compras
Content-Type: application/json
```

```json
{
  "proveedorId": 1,
  "usuarioId": 1,
  "descuentoTotal": 0,
  "detalle": "Compra de reposición",
  "observaciones": "Ingreso a almacén principal",
  "detalleCompra": [
    {
      "productoId": 1,
      "almacenId": 1,
      "cantidad": 10,
      "precioUnitarioCompra": 25.50,
      "observaciones": "Producto de prueba"
    }
  ]
}
```

Respuesta `201 Created`:

```json
{
  "id": 1,
  "codigo": "BLUMC-00001",
  "fecha": "2026-12-12T00:00:00Z",
  "proveedorId": 1,
  "proveedorRazonSocial": "Proveedor Demo",
  "proveedorNroIdentificacion": "00000000",
  "usuarioId": 1,
  "descuentoTotal": 0,
  "estado": "RECIBIDA",
  "detalle": "Compra de reposición",
  "observaciones": "Ingreso a almacén principal"
}
```

El campo `username` no se incluye todavía porque el microservicio de seguridad
(`security`) se implementará en una etapa posterior.
