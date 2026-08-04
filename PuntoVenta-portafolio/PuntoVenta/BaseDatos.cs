using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using Microsoft.Data.Sqlite;

namespace PuntoVenta
{
    /// <summary>
    /// Acceso centralizado a la base de datos SQLite.
    /// - La BD es un único archivo (puntoventa.db) junto al ejecutable: no requiere
    ///   instalar ningún servidor en la PC del cliente.
    /// - Inicializar() crea las tablas la primera vez y siembra el usuario admin.
    /// - Métodos auxiliares (Consultar / EjecutarEscalar / EjecutarComando) para
    ///   operaciones simples; ObtenerConexion() para transacciones (ventas, etc.).
    /// </summary>
    public static class BaseDatos
    {
        private static readonly string RutaBd =
            Path.Combine(AppContext.BaseDirectory, "puntoventa.db");

        public static string CadenaConexion => $"Data Source={RutaBd}";

        /// <summary>Ruta del archivo de base de datos (para respaldos).</summary>
        public static string RutaArchivo => RutaBd;

        /// <summary>Devuelve una conexión abierta con llaves foráneas activadas.</summary>
        public static SqliteConnection ObtenerConexion()
        {
            var conexion = new SqliteConnection(CadenaConexion);
            conexion.Open();

            using (var pragma = conexion.CreateCommand())
            {
                // - foreign_keys: SQLite las desactiva por defecto; se activan por conexión.
                // - journal_mode=WAL: modo de registro más robusto; permite leer mientras se
                //   escribe y reduce los "database is locked" (persiste en el archivo).
                // - busy_timeout: si el archivo está ocupado, espera hasta 5 s en vez de fallar.
                // - synchronous=NORMAL: seguro con WAL y más rápido.
                // (Ninguno cambia la lógica del negocio; solo hacen más robusto el acceso.)
                pragma.CommandText =
                    "PRAGMA foreign_keys = ON;" +
                    "PRAGMA journal_mode = WAL;" +
                    "PRAGMA busy_timeout = 5000;" +
                    "PRAGMA synchronous = NORMAL;";
                pragma.ExecuteNonQuery();
            }

            return conexion;
        }

        /// <summary>Crea las tablas (si no existen) y siembra el admin. Llamar al inicio.</summary>
        public static void Inicializar()
        {
            using var conexion = ObtenerConexion();

            using (var cmd = conexion.CreateCommand())
            {
                cmd.CommandText = EsquemaSql;
                cmd.ExecuteNonQuery();
            }

            MigrarEsquema(conexion);
            SembrarAdmin(conexion);
        }

        /// <summary>Agrega columnas nuevas a tablas existentes sin perder datos.</summary>
        private static void MigrarEsquema(SqliteConnection con)
        {
            AgregarColumnaSiFalta(con, "Productos", "Proveedor", "TEXT");
            AgregarColumnaSiFalta(con, "Productos", "Camion", "TEXT");
            AgregarColumnaSiFalta(con, "Clientes", "Cajas", "INTEGER NOT NULL DEFAULT 0");
            AgregarColumnaSiFalta(con, "Clientes", "Estado", "TEXT NOT NULL DEFAULT 'Libre'");

            // Desglose por calidad del inventario (suma = kilos totales en productos por peso)
            AgregarColumnaSiFalta(con, "Productos", "PrimeraKg", "REAL NOT NULL DEFAULT 0");
            AgregarColumnaSiFalta(con, "Productos", "SegundaKg", "REAL NOT NULL DEFAULT 0");
            AgregarColumnaSiFalta(con, "Productos", "GrandesKg", "REAL NOT NULL DEFAULT 0");
            AgregarColumnaSiFalta(con, "Productos", "DesperdicioKg", "REAL NOT NULL DEFAULT 0");

            // Inicial: peso original del lote. NO baja con las ventas (fijo).
            // Invariante: General (Cantidad) + suma de tipos = Inicial.
            AgregarColumnaSiFalta(con, "Productos", "InicialKg", "REAL NOT NULL DEFAULT 0");
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    @"UPDATE Productos SET InicialKg = Cantidad + PrimeraKg + SegundaKg + GrandesKg + DesperdicioKg
                      WHERE InicialKg = 0 AND (Cantidad + PrimeraKg + SegundaKg + GrandesKg + DesperdicioKg) > 0;";
                cmd.ExecuteNonQuery();
            }

            // Limpieza de residuos de punto flotante (p. ej. Pendiente = 3E-13 que debería ser 0).
            // Se redondea a 2 decimales para que no rompan la lectura ni las sumas.
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    @"UPDATE Ventas SET
                          Total     = ROUND(Total, 2),
                          Pagado    = ROUND(Pagado, 2),
                          Pendiente = ROUND(Pendiente, 2)
                      WHERE Total <> ROUND(Total,2) OR Pagado <> ROUND(Pagado,2) OR Pendiente <> ROUND(Pendiente,2);";
                cmd.ExecuteNonQuery();
            }

            // Deuda con el proveedor por la compra del lote (0 = se le pagó completo).
            AgregarColumnaSiFalta(con, "Productos", "DeudaProveedor", "REAL NOT NULL DEFAULT 0");

            // Desglose por calidad + origen (proveedor/camión) que se vendió en cada línea
            AgregarColumnaSiFalta(con, "VentaDetalle", "PrimeraKg", "REAL NOT NULL DEFAULT 0");
            AgregarColumnaSiFalta(con, "VentaDetalle", "SegundaKg", "REAL NOT NULL DEFAULT 0");
            AgregarColumnaSiFalta(con, "VentaDetalle", "GrandesKg", "REAL NOT NULL DEFAULT 0");
            AgregarColumnaSiFalta(con, "VentaDetalle", "DesperdicioKg", "REAL NOT NULL DEFAULT 0");
            AgregarColumnaSiFalta(con, "VentaDetalle", "Proveedor", "TEXT");
            AgregarColumnaSiFalta(con, "VentaDetalle", "Camion", "TEXT");

            // Cajas prestadas al cliente en la venta (queda a deber esas cajas)
            AgregarColumnaSiFalta(con, "Ventas", "CajasPrestadas", "INTEGER NOT NULL DEFAULT 0");
            // Precio de la caja/tara (para cobrar cajas prestadas que no se devuelven).
            AgregarColumnaSiFalta(con, "Taras", "Precio", "REAL NOT NULL DEFAULT 0");

            // ===== LOTES: cada producto puede tener varios lotes (proveedor + lote + fecha + kg) =====
            // El "general" del producto (Productos.Cantidad) = suma de sus lotes activos.
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Lotes (
                    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductoId INTEGER NOT NULL,
                    Proveedor  TEXT,
                    Lote       TEXT,
                    Cantidad   REAL    NOT NULL DEFAULT 0,
                    Fecha      TEXT    NOT NULL DEFAULT (datetime('now','localtime')),
                    Activo     INTEGER NOT NULL DEFAULT 1,
                    FOREIGN KEY (ProductoId) REFERENCES Productos(Id)
                );";
                cmd.ExecuteNonQuery();
            }
            // Backfill idempotente: al stock ya existente que no tenga lote, se le crea un lote inicial.
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO Lotes (ProductoId, Proveedor, Lote, Cantidad, Fecha)
                    SELECT p.Id, p.Proveedor, COALESCE(NULLIF(TRIM(p.Camion),''),'Lote inicial'),
                           p.Cantidad, COALESCE(p.Fecha, datetime('now','localtime'))
                    FROM Productos p
                    WHERE p.Activo = 1 AND p.Cantidad > 0
                      AND NOT EXISTS (SELECT 1 FROM Lotes l WHERE l.ProductoId = p.Id);";
                cmd.ExecuteNonQuery();
            }

            // ===== TIPOS DE CALIDAD ILIMITADOS =====
            // Catálogo de tipos (Primera, Segunda, ... + los que agregue el usuario).
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Tipos (
                    Id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT    NOT NULL,
                    Activo INTEGER NOT NULL DEFAULT 1,
                    Orden  INTEGER NOT NULL DEFAULT 0
                );";
                cmd.ExecuteNonQuery();
            }
            // Quitar tipos DUPLICADOS por nombre (de versiones anteriores): se conserva el de menor Id.
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = @"DELETE FROM Tipos
                    WHERE Id NOT IN (SELECT MIN(Id) FROM Tipos GROUP BY LOWER(TRIM(Nombre)));";
                cmd.ExecuteNonQuery();
            }
            // Sembrar los 4 tipos estándar si aún no están.
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO Tipos (Nombre, Activo, Orden)
                    SELECT v.n, 1, v.o FROM
                      (SELECT 'Primera' AS n, 1 AS o UNION ALL SELECT 'Segunda',2 UNION ALL
                       SELECT 'Grandes',3 UNION ALL SELECT 'Desperdicio',4) v
                    WHERE NOT EXISTS (SELECT 1 FROM Tipos t WHERE LOWER(t.Nombre) = LOWER(v.n));";
                cmd.ExecuteNonQuery();
            }
            // Kg acumulado por tipo en cada producto/lote (reemplaza las columnas fijas).
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS ProductoTipos (
                    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductoId INTEGER NOT NULL,
                    Tipo       TEXT    NOT NULL,
                    Kg         REAL    NOT NULL DEFAULT 0,
                    UNIQUE (ProductoId, Tipo)
                );";
                cmd.ExecuteNonQuery();
            }
            // Backfill idempotente: pasar las columnas fijas a ProductoTipos (INSERT OR IGNORE no duplica).
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = @"INSERT OR IGNORE INTO ProductoTipos (ProductoId, Tipo, Kg)
                    SELECT Id, 'Primera', PrimeraKg FROM Productos WHERE PrimeraKg > 0
                    UNION ALL SELECT Id, 'Segunda', SegundaKg FROM Productos WHERE SegundaKg > 0
                    UNION ALL SELECT Id, 'Grandes', GrandesKg FROM Productos WHERE GrandesKg > 0
                    UNION ALL SELECT Id, 'Desperdicio', DesperdicioKg FROM Productos WHERE DesperdicioKg > 0;";
                cmd.ExecuteNonQuery();
            }
            // Tipo vendido en cada línea (para el reembolso y el corte por tipo).
            AgregarColumnaSiFalta(con, "VentaDetalle", "TipoVendido", "TEXT");
            AgregarColumnaSiFalta(con, "VentaDetalle", "TipoKg", "REAL NOT NULL DEFAULT 0");

            // Contabilidad (Balance): columnas Activo/Pasivo/Capital (por si la tabla es previa).
            AgregarColumnaSiFalta(con, "ContabilidadRegistros", "TotalActivo", "REAL NOT NULL DEFAULT 0");
            AgregarColumnaSiFalta(con, "ContabilidadRegistros", "TotalPasivo", "REAL NOT NULL DEFAULT 0");
            AgregarColumnaSiFalta(con, "ContabilidadRegistros", "Capital", "REAL NOT NULL DEFAULT 0");

            // Limpieza de residuos de punto flotante en PRODUCTOS y sus tipos (p. ej.
            // Cantidad = 1.77E-15 que debería ser 0). Los kilos se redondean a 3 decimales
            // (conserva gramos) y el dinero a 2. Evita que rompan la búsqueda/lectura.
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    @"UPDATE Productos SET
                          Cantidad      = ROUND(Cantidad, 3),
                          InicialKg     = ROUND(InicialKg, 3),
                          PrimeraKg     = ROUND(PrimeraKg, 3),
                          SegundaKg     = ROUND(SegundaKg, 3),
                          GrandesKg     = ROUND(GrandesKg, 3),
                          DesperdicioKg = ROUND(DesperdicioKg, 3),
                          Costo         = ROUND(Costo, 2),
                          Precio        = ROUND(Precio, 2);";
                cmd.ExecuteNonQuery();
            }
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "UPDATE ProductoTipos SET Kg = ROUND(Kg, 3);";
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Máximo de tipos de calidad permitidos (los 4 base + los que agregue el usuario).</summary>
        public const int MaxTipos = 8;

        /// <summary>Nombres de los tipos de calidad activos (sin duplicados, para los desplegables).</summary>
        public static List<string> TiposActivos()
        {
            var lista = new List<string>();
            try
            {
                // GROUP BY para no repetir un mismo nombre aunque hubiera duplicados en la tabla.
                var t = Consultar("SELECT Nombre FROM Tipos WHERE Activo = 1 GROUP BY LOWER(TRIM(Nombre)) ORDER BY MIN(Orden), Nombre;");
                foreach (DataRow r in t.Rows) lista.Add(r["Nombre"].ToString());
            }
            catch { }
            if (lista.Count == 0) lista.AddRange(new[] { "Primera", "Segunda", "Grandes", "Desperdicio" });
            return lista;
        }

        // ¿El nombre del tipo empieza por un número (dígito, o un signo como # ° seguido de dígito)?
        private static bool TipoEsNumerico(string t)
        {
            if (string.IsNullOrWhiteSpace(t)) return false;
            foreach (char c in t.Trim())
            {
                if (char.IsDigit(c)) return true;   // llegó a un dígito antes que a una letra
                if (char.IsLetter(c)) return false; // empieza con texto
                // signos/espacios (#, °, º, ., -, espacio): seguir buscando
            }
            return false;
        }

        // Primer número dentro del nombre (para ordenar los numéricos por su valor).
        private static int NumeroDe(string t)
        {
            var m = System.Text.RegularExpressions.Regex.Match(t ?? "", @"\d+");
            return (m.Success && int.TryParse(m.Value, out int v)) ? v : int.MaxValue;
        }

        // Tipos activos ordenados para mostrar/vender:
        //   Primera, Segunda, [tipos NUEVOS numéricos], Grandes, [tipos NUEVOS de texto], Desperdicio (siempre al final).
        // Un tipo nuevo que empieza por número va ANTES de Grandes; si no, va DESPUÉS.
        public static List<string> TiposOrdenados()
        {
            int Rango(string t)
            {
                string n = t.Trim().ToLower();
                if (n == "desperdicio") return 100;   // siempre al final
                if (n == "grandes") return 50;        // pivote
                if (n == "primera") return 10;
                if (n == "segunda") return 20;
                return TipoEsNumerico(t) ? 40 : 60;   // numérico antes de Grandes(50); texto después
            }

            var lista = new List<string>(TiposActivos());
            lista.Sort((a, b) =>
            {
                int ra = Rango(a), rb = Rango(b);
                if (ra != rb) return ra.CompareTo(rb);
                int na = NumeroDe(a), nb = NumeroDe(b);
                if (na != nb) return na.CompareTo(nb);
                return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
            });
            return lista;
        }

        private static void AgregarColumnaSiFalta(SqliteConnection con, string tabla, string columna, string tipo)
        {
            bool existe = false;
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = $"PRAGMA table_info({tabla});";
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    if (string.Equals(r["name"].ToString(), columna, StringComparison.OrdinalIgnoreCase))
                    {
                        existe = true;
                        break;
                    }
                }
            }
            if (!existe)
            {
                using var cmd = con.CreateCommand();
                cmd.CommandText = $"ALTER TABLE {tabla} ADD COLUMN {columna} {tipo};";
                cmd.ExecuteNonQuery();
            }
        }

        // ===================== MÉTODOS AUXILIARES =====================

        /// <summary>Ejecuta INSERT/UPDATE/DELETE. Devuelve filas afectadas.</summary>
        public static int EjecutarComando(string sql, Dictionary<string, object> parametros = null)
        {
            using var con = ObtenerConexion();
            using var cmd = con.CreateCommand();
            cmd.CommandText = sql;
            AgregarParametros(cmd, parametros);
            return cmd.ExecuteNonQuery();
        }

        /// <summary>Ejecuta una consulta que devuelve un único valor (COUNT, SUM, etc.).</summary>
        public static object EjecutarEscalar(string sql, Dictionary<string, object> parametros = null)
        {
            using var con = ObtenerConexion();
            using var cmd = con.CreateCommand();
            cmd.CommandText = sql;
            AgregarParametros(cmd, parametros);
            return cmd.ExecuteScalar();
        }

        /// <summary>Ejecuta un SELECT y devuelve los resultados en una DataTable.</summary>
        public static DataTable Consultar(string sql, Dictionary<string, object> parametros = null)
        {
            using var con = ObtenerConexion();
            using var cmd = con.CreateCommand();
            cmd.CommandText = sql;
            AgregarParametros(cmd, parametros);

            using var reader = cmd.ExecuteReader();

            // Se llena manualmente (sin usar tabla.Load) para NO inferir claves primarias.
            // Con JOINs que repiten Id, Load fallaría con "Failed to enable constraints".
            var tabla = new DataTable();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                string nombre = reader.GetName(i);
                // Evitar choque si una consulta repite un nombre de columna
                if (tabla.Columns.Contains(nombre)) nombre = nombre + "_" + i;
                tabla.Columns.Add(nombre, typeof(object));
            }

            while (reader.Read())
            {
                var fila = tabla.NewRow();
                for (int i = 0; i < reader.FieldCount; i++)
                    fila[i] = reader.IsDBNull(i) ? DBNull.Value : reader.GetValue(i);
                tabla.Rows.Add(fila);
            }
            return tabla;
        }

        /// <summary>
        /// Convierte a decimal de forma SEGURA cualquier valor de la BD, incluso si viene en
        /// notación científica (p. ej. "3E-13", residuos de punto flotante). Nunca lanza
        /// excepción; si no se puede interpretar, devuelve 0.
        /// </summary>
        public static decimal ADecimal(object valor)
        {
            if (valor == null || valor == DBNull.Value) return 0m;
            if (valor is decimal dec) return dec;
            if (valor is double dbl) return (decimal)dbl;
            if (valor is float flt) return (decimal)flt;
            if (valor is long lng) return lng;
            if (valor is int ent) return ent;

            string s = valor.ToString();
            if (string.IsNullOrWhiteSpace(s)) return 0m;

            var ci = System.Globalization.CultureInfo.InvariantCulture;
            var estilo = System.Globalization.NumberStyles.Any;   // incluye exponente (3E-13)
            if (decimal.TryParse(s, estilo, ci, out decimal d)) return d;
            if (double.TryParse(s, estilo, ci, out double db)) return (decimal)db;
            if (decimal.TryParse(s, estilo, System.Globalization.CultureInfo.CurrentCulture, out decimal d2)) return d2;
            return 0m;
        }

        /// <summary>Agrega parámetros (@nombre) a un comando de forma segura.</summary>
        public static void AgregarParametros(SqliteCommand cmd, Dictionary<string, object> parametros)
        {
            if (parametros == null) return;

            foreach (var par in parametros)
            {
                cmd.Parameters.AddWithValue(par.Key, par.Value ?? DBNull.Value);
            }
        }

        // ===================== SIEMBRA INICIAL =====================

        private static void SembrarAdmin(SqliteConnection conexion)
        {
            long usuarios;
            using (var cmd = conexion.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Usuarios;";
                usuarios = (long)cmd.ExecuteScalar();
            }

            if (usuarios > 0) return; // ya hay usuarios, no sembrar

            using (var cmd = conexion.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO Usuarios (Usuario, ClaveHash, Nombre, Tipo, PreguntaSeguridad, RespuestaSeguridad)
                    VALUES (@usuario, @claveHash, @nombre, @tipo, @pregunta, @respuesta);";
                cmd.Parameters.AddWithValue("@usuario", "admin");
                cmd.Parameters.AddWithValue("@claveHash", Seguridad.GenerarHash("123456"));
                cmd.Parameters.AddWithValue("@nombre", "Administrador");
                cmd.Parameters.AddWithValue("@tipo", "admin");
                cmd.Parameters.AddWithValue("@pregunta", "¿Cuál es el nombre de tu primera mascota?");
                cmd.Parameters.AddWithValue("@respuesta", "perro");
                cmd.ExecuteNonQuery();
            }
        }

        // ===================== ESQUEMA =====================

        private const string EsquemaSql = @"
CREATE TABLE IF NOT EXISTS Usuarios (
    Id                  INTEGER PRIMARY KEY AUTOINCREMENT,
    Usuario             TEXT    NOT NULL UNIQUE,
    ClaveHash           TEXT    NOT NULL,
    Nombre              TEXT    NOT NULL,
    Tipo                TEXT    NOT NULL CHECK (Tipo IN ('admin','user')),
    Activo              INTEGER NOT NULL DEFAULT 1,
    PreguntaSeguridad   TEXT,
    RespuestaSeguridad  TEXT,
    FechaRegistro       TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);

CREATE TABLE IF NOT EXISTS Productos (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Descripcion  TEXT    NOT NULL,
    Precio       REAL    NOT NULL,
    Costo        REAL    NOT NULL DEFAULT 0,
    Cantidad     REAL    NOT NULL DEFAULT 0,
    Unidad       TEXT    NOT NULL DEFAULT 'Kilos'
                 CHECK (Unidad IN ('Kilos','Gramos','Toneladas','Piezas')),
    Activo       INTEGER NOT NULL DEFAULT 1,
    Fecha        TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);

CREATE TABLE IF NOT EXISTS Taras (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Caja          TEXT    NOT NULL UNIQUE,
    PesoKilos     REAL    NOT NULL,
    FechaRegistro TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);

-- Bitácora de desperdicio (merma) con fecha, para poder verlo por periodo en el Corte de Caja.
CREATE TABLE IF NOT EXISTS Desperdicios (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    ProductoId   INTEGER,
    Descripcion  TEXT,
    Kg           REAL    NOT NULL DEFAULT 0,
    Origen       TEXT,
    Fecha        TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);

-- Pagos hechos al proveedor para saldar la deuda de un lote comprado a crédito/abono.
CREATE TABLE IF NOT EXISTS PagosProveedor (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    ProductoId  INTEGER,
    Proveedor   TEXT,
    Descripcion TEXT,
    Monto       REAL    NOT NULL DEFAULT 0,
    DeudaAntes  REAL    NOT NULL DEFAULT 0,
    DeudaDespues REAL   NOT NULL DEFAULT 0,
    Fecha       TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);

-- Cobros de cajas prestadas que el cliente ya no devolvió (se le cobraron). Guarda el ticket.
CREATE TABLE IF NOT EXISTS CobrosCaja (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    ClienteId   INTEGER,
    Cliente     TEXT,
    Cajas       INTEGER NOT NULL DEFAULT 0,
    PrecioUnit  REAL    NOT NULL DEFAULT 0,
    Total       REAL    NOT NULL DEFAULT 0,
    Restante    INTEGER NOT NULL DEFAULT 0,
    Fecha       TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);

-- ===== CONTABILIDAD =====
-- Un registro contable (Balance General) guardado por período: día, semana o mes.
CREATE TABLE IF NOT EXISTS ContabilidadRegistros (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    TipoPeriodo    TEXT    NOT NULL DEFAULT 'Diario',   -- Diario / Semanal / Mensual
    Desde          TEXT    NOT NULL,
    Hasta          TEXT    NOT NULL,
    TotalActivo    REAL    NOT NULL DEFAULT 0,
    TotalPasivo    REAL    NOT NULL DEFAULT 0,
    Capital        REAL    NOT NULL DEFAULT 0,
    Notas          TEXT,
    FechaGuardado  TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);

-- Cada línea (movimiento) de un balance: Activo o Pasivo, automático o manual.
CREATE TABLE IF NOT EXISTS ContabilidadMovimientos (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    RegistroId  INTEGER NOT NULL,
    Tipo        TEXT    NOT NULL,   -- Activo / Pasivo
    Concepto    TEXT    NOT NULL,
    Monto       REAL    NOT NULL DEFAULT 0,
    Origen      TEXT    NOT NULL DEFAULT 'Manual',   -- Automatico / Manual
    FOREIGN KEY (RegistroId) REFERENCES ContabilidadRegistros(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Clientes (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre        TEXT    NOT NULL UNIQUE,
    Activo        INTEGER NOT NULL DEFAULT 1,
    FechaRegistro TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);

CREATE TABLE IF NOT EXISTS Ventas (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    Folio      TEXT    NOT NULL UNIQUE,
    Cliente    TEXT    NOT NULL,
    Fecha      TEXT    NOT NULL DEFAULT (datetime('now','localtime')),
    Total      REAL    NOT NULL,
    Pagado     REAL    NOT NULL DEFAULT 0,
    Pendiente  REAL    NOT NULL DEFAULT 0,
    FormaPago  TEXT    NOT NULL CHECK (FormaPago IN ('Efectivo','Crédito','Abono')),
    UsuarioId  INTEGER NOT NULL,
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id)
);

CREATE TABLE IF NOT EXISTS VentaDetalle (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    VentaId       INTEGER NOT NULL,
    ProductoId    INTEGER,
    Descripcion   TEXT    NOT NULL,
    PesoBruto     REAL    NOT NULL,
    TaraNombre    TEXT    NOT NULL DEFAULT 'Sin tara',
    NumCajas      INTEGER NOT NULL DEFAULT 1,
    TaraTotal     REAL    NOT NULL DEFAULT 0,
    PesoNeto      REAL    NOT NULL,
    PrecioxKg     REAL    NOT NULL,
    Subtotal      REAL    NOT NULL,
    FOREIGN KEY (VentaId)    REFERENCES Ventas(Id) ON DELETE CASCADE,
    FOREIGN KEY (ProductoId) REFERENCES Productos(Id)
);

CREATE TABLE IF NOT EXISTS Pagos (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
    VentaId         INTEGER NOT NULL,
    Monto           REAL    NOT NULL,
    Fecha           TEXT    NOT NULL DEFAULT (datetime('now','localtime')),
    SaldoPendiente  REAL    NOT NULL,
    FormaPago       TEXT,
    Referencia      TEXT,
    FOREIGN KEY (VentaId) REFERENCES Ventas(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Reembolsos (
    Id                INTEGER PRIMARY KEY AUTOINCREMENT,
    VentaId           INTEGER NOT NULL,
    NumeroReembolso   INTEGER NOT NULL,
    Fecha             TEXT    NOT NULL DEFAULT (datetime('now','localtime')),
    Motivo            TEXT,
    MontoReembolsado  REAL    NOT NULL,
    AgregarInventario INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (VentaId) REFERENCES Ventas(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS ReembolsoDetalle (
    Id               INTEGER PRIMARY KEY AUTOINCREMENT,
    ReembolsoId      INTEGER NOT NULL,
    VentaDetalleId   INTEGER,
    Descripcion      TEXT    NOT NULL,
    CantidadDevuelta REAL    NOT NULL,
    Monto            REAL    NOT NULL,
    FOREIGN KEY (ReembolsoId)    REFERENCES Reembolsos(Id) ON DELETE CASCADE,
    FOREIGN KEY (VentaDetalleId) REFERENCES VentaDetalle(Id)
);

CREATE TABLE IF NOT EXISTS Bitacora (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Usuario     TEXT    NOT NULL,
    Tipo        TEXT    NOT NULL,
    FechaHora   TEXT    NOT NULL DEFAULT (datetime('now','localtime')),
    TipoUsuario TEXT
);

CREATE TABLE IF NOT EXISTS Configuracion (
    Id    INTEGER PRIMARY KEY AUTOINCREMENT,
    Clave TEXT NOT NULL UNIQUE,
    Valor TEXT
);

CREATE INDEX IF NOT EXISTS idx_ventas_fecha       ON Ventas(Fecha);
CREATE INDEX IF NOT EXISTS idx_ventas_folio       ON Ventas(Folio);
CREATE INDEX IF NOT EXISTS idx_ventadetalle_venta ON VentaDetalle(VentaId);
CREATE INDEX IF NOT EXISTS idx_pagos_venta        ON Pagos(VentaId);
CREATE INDEX IF NOT EXISTS idx_reembolsos_venta   ON Reembolsos(VentaId);
";
    }
}
