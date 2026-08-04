-- Tabla Usuarios
CREATE TABLE Usuarios (
    ID INTEGER PRIMARY KEY AUTOINCREMENT,
    Usuario TEXT UNIQUE NOT NULL,
    Clave TEXT NOT NULL,
    Nombre TEXT NOT NULL,
    Tipo TEXT NOT NULL,
    Activo INTEGER DEFAULT 1
);

-- Tabla Productos
CREATE TABLE Productos (
    ID INTEGER PRIMARY KEY AUTOINCREMENT,
    Descripcion TEXT NOT NULL,
    Precio REAL NOT NULL,
    Costo REAL,
    Cantidad INTEGER NOT NULL,
    Fecha DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Tabla Proveedores
CREATE TABLE Proveedores (
    ID INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre TEXT NOT NULL,
    RFC TEXT,
    Telefono TEXT,
    Email TEXT,
    Direccion TEXT,
    Ciudad TEXT
);

-- Tabla Ventas
CREATE TABLE Ventas (
    ID INTEGER PRIMARY KEY AUTOINCREMENT,
    Folio TEXT UNIQUE NOT NULL,
    Cliente TEXT NOT NULL,
    Fecha DATETIME DEFAULT CURRENT_TIMESTAMP,
    Total REAL NOT NULL,
    Pagado REAL DEFAULT 0,
    Pendiente REAL DEFAULT 0,
    UsuarioID INTEGER NOT NULL,
    FOREIGN KEY (UsuarioID) REFERENCES Usuarios(ID)
);

-- Tabla Historial
CREATE TABLE Historial (
    ID INTEGER PRIMARY KEY AUTOINCREMENT,
    VentaID INTEGER NOT NULL,
    ProductoID INTEGER NOT NULL,
    Cantidad INTEGER NOT NULL,
    Precio REAL NOT NULL,
    Fecha DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (VentaID) REFERENCES Ventas(ID),
    FOREIGN KEY (ProductoID) REFERENCES Productos(ID)
);

-- Tabla Abonos
CREATE TABLE Abonos (
    ID INTEGER PRIMARY KEY AUTOINCREMENT,
    VentaID INTEGER NOT NULL,
    Monto REAL NOT NULL,
    Fecha DATETIME DEFAULT CURRENT_TIMESTAMP,
    FormaPago TEXT,
    Referencia TEXT,
    FOREIGN KEY (VentaID) REFERENCES Ventas(ID)
);

-- Tabla Configuración
CREATE TABLE Configuracion (
    ID INTEGER PRIMARY KEY AUTOINCREMENT,
    Clave TEXT UNIQUE NOT NULL,
    Valor TEXT
);

-- Insertar usuario por defecto
INSERT INTO Usuarios (Usuario, Clave, Nombre, Tipo) VALUES ('admin', '123456', 'Administrador', 'admin');