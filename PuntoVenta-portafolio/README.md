# MyBusiness POS — Punto de Venta para venta de papaya al mayoreo

Sistema de **Punto de Venta (POS) de escritorio** desarrollado en **C# / .NET 8 (Windows Forms)**, pensado para un negocio real de venta de papaya al mayoreo (venta **por peso**, manejo de **crédito**, **cajas prestadas**, **proveedores** y **corte de caja**).

Es una aplicación **monolítica de un solo ejecutable** (self-contained), con base de datos local **SQLite**, tickets imprimibles en impresora térmica y un flujo pensado para usarse rápido con teclado en el mostrador.

> Proyecto desarrollado de principio a fin: diseño de base de datos, lógica de negocio, interfaz, impresión de tickets y empaquetado.

---

## ✨ Características principales

- **Ventas por peso** con cálculo automático de bruto − tara = neto, y precio por kilo.
- **Tipos de producto** configurables (Primera / Segunda / Grandes / Desperdicio) con inventario por tipo.
- **Formas de pago:** efectivo, **crédito** y **abonos** (pagos parciales con historial).
- **Cobro en efectivo con cálculo de cambio** (cuánto paga el cliente → cuánto se le regresa).
- **Reembolsos / devoluciones** parciales de venta (efectivo y crédito), con reintegro a inventario.
- **Cajas prestadas** a clientes: préstamo, **devolución** (no cobra) y **cobro** (sí cobra), diferenciados para que el corte cuadre.
- **Proveedores:** compras por lote, deuda, pagos y tickets.
- **Corte de caja** completo: separa *ventas del período* del *dinero realmente en caja* (efectivo, cobros de crédito, cobros de cajas, reembolsos y pagos a proveedores).
- **Contabilidad básica** tipo Balance (Activo = Pasivo + Capital) con registros por período.
- **Impresión de tickets** (PrintDocument) con logo del negocio, guardado automático a PDF/imagen como respaldo.
- **Multiusuario** con roles (administrador / usuario), **bitácora de accesos** y recuperación de contraseña.
- **Respaldos** de la base de datos y utilidades de mantenimiento.

---

## 🛠️ Tecnologías

| Área | Tecnología |
|------|------------|
| Lenguaje | C# |
| Framework | .NET 8 (`net8.0-windows`) |
| Interfaz | Windows Forms |
| Base de datos | SQLite (`Microsoft.Data.Sqlite`) |
| Serialización | Newtonsoft.Json |
| Impresión | `System.Drawing.Printing` (PrintDocument) |
| Empaquetado | Publicación *single-file self-contained* (un solo `.exe`) |

---

## 🧱 Arquitectura y organización

El proyecto sigue un enfoque práctico por **pantallas (Forms)** más **clases de apoyo** transversales:

- `Shell.cs` — ventana única que hospeda todas las vistas (navegación sin abrir ventanas nuevas).
- `BaseDatos.cs` — capa de acceso a datos: conexión SQLite (WAL, *busy timeout*), migraciones de esquema y utilidades (p. ej. lectura robusta de decimales).
- `Form_RealizarVentas.cs` — flujo principal de venta (carrito, tipos, formas de pago, tickets).
- `Form_CorteCaja.cs` — corte de caja con separación de *vendido* vs *dinero en caja*.
- `Form_VerClientes.cs` — clientes, crédito y **cajas prestadas** (devolver / cobrar).
- `Form_Contabilidad.cs` — balance (Activo / Pasivo / Capital) y registros.
- `Impresion.cs`, `Ticket*.cs`, `Recursos.cs` — generación e impresión de tickets y logo.
- `Cobro.cs`, `Responsive.cs`, `Pantalla.cs`, `Atajos.cs` — utilidades de interfaz (cobro/cambio, reacomodo responsivo, atajos de teclado).

La base de datos se crea/actualiza automáticamente al iniciar (`PuntoVenta.sql` documenta el esquema base).

---

## ▶️ Cómo compilar y ejecutar

Requisitos: **.NET 8 SDK** en Windows.

```bash
# Restaurar y ejecutar
dotnet run --project PuntoVenta/PuntoVenta.csproj
```

Publicar como un solo ejecutable:

```bash
dotnet publish PuntoVenta/PuntoVenta.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

La aplicación crea su base de datos SQLite (`puntoventa.db`) junto al ejecutable en el primer arranque.

---

## 📌 Notas

- La base de datos y las carpetas de salida (`bin/`, `obj/`, publicaciones) **no** se incluyen en el repositorio (ver `.gitignore`); son datos locales / artefactos de compilación.
- Proyecto real en uso; los nombres/logos de negocio se manejan como recursos reemplazables.
