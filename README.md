that code for the query database is it:

--begin
create database MVCCRUD
go 
use MVCCRUD
GO

-- Gestión de usuarios
CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Clave NVARCHAR(255) NOT NULL,
    Estado BIT NOT NULL,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE()
);

-- Gestión de inventarios
CREATE TABLE Categorias (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(255)
);

CREATE TABLE Proveedores (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Contacto NVARCHAR(100),
    Telefono NVARCHAR(20),
    Email NVARCHAR(100)
);

CREATE TABLE Productos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(255),
    Precio DECIMAL(18, 2) NOT NULL,
    Stock INT NOT NULL,
    CategoriaId INT,
    ProveedorId INT,
    FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id),
    FOREIGN KEY (ProveedorId) REFERENCES Proveedores(Id)
);

CREATE TABLE MovimientosInventario (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ProductoId INT NOT NULL,
    Cantidad INT NOT NULL,
    TipoMovimiento NVARCHAR(50) NOT NULL, -- Entrada o Salida
    FechaMovimiento DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (ProductoId) REFERENCES Productos(Id)
);

-- Gestión financiera
CREATE TABLE Clientes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100),
    Telefono NVARCHAR(20),
    Direccion NVARCHAR(255)
);

CREATE TABLE Facturas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ClienteId INT NOT NULL,
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    Total DECIMAL(18, 2) NOT NULL,
    Estado NVARCHAR(50) NOT NULL, -- Pagada, Pendiente, Anulada
    FOREIGN KEY (ClienteId) REFERENCES Clientes(Id)
);
--hasta aqui	
CREATE TABLE Pagos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FacturaId INT NOT NULL,
    Monto DECIMAL(18, 2) NOT NULL,
    FechaPago DATETIME NOT NULL DEFAULT GETDATE(),
    MetodoPago NVARCHAR(50) NOT NULL, -- Efectivo, Tarjeta, Transferencia
    FOREIGN KEY (FacturaId) REFERENCES Facturas(Id)
);
--hasta aqui
CREATE TABLE Cuentas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NombreCuenta NVARCHAR(100) NOT NULL,
    TipoCuenta NVARCHAR(50) NOT NULL, -- Corriente, Ahorro
    SaldoActual DECIMAL(18, 2) NOT NULL
);

CREATE TABLE Transacciones (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CuentaId INT NOT NULL,
    TipoTransaccion NVARCHAR(50) NOT NULL, -- Ingreso o Gasto
    Monto DECIMAL(18, 2) NOT NULL,
    FechaTransaccion DATETIME NOT NULL DEFAULT GETDATE(),
    Descripcion NVARCHAR(255),
    FOREIGN KEY (CuentaId) REFERENCES Cuentas(Id)
);

-- Gestión de recursos humanos
CREATE TABLE Departamentos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(255)
);

CREATE TABLE Cargos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(255),
    SueldoBase DECIMAL(18, 2) NOT NULL
);

CREATE TABLE Empleados (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    FechaIngreso DATETIME NOT NULL,
    CargoId INT NOT NULL,
    Salario DECIMAL(18, 2) NOT NULL,
    DepartamentoId INT,
    FOREIGN KEY (CargoId) REFERENCES Cargos(Id),
    FOREIGN KEY (DepartamentoId) REFERENCES Departamentos(Id)
);

CREATE TABLE Nominas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    EmpleadoId INT NOT NULL,
    FechaPago DATETIME NOT NULL DEFAULT GETDATE(),
    Monto DECIMAL(18, 2) NOT NULL,
    Descripcion NVARCHAR(255),
    FOREIGN KEY (EmpleadoId) REFERENCES Empleados(Id)
);

-- Gestión de clientes (CRM)
CREATE TABLE Interacciones (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ClienteId INT NOT NULL,
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    Descripcion NVARCHAR(255),
    TipoInteraccion NVARCHAR(50) NOT NULL, -- Llamada, Reunión, Correo
    FOREIGN KEY (ClienteId) REFERENCES Clientes(Id)
);

CREATE TABLE Ventas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ClienteId INT NOT NULL,
    FechaVenta DATETIME NOT NULL DEFAULT GETDATE(),
    TotalVenta DECIMAL(18, 2) NOT NULL,
    Estado NVARCHAR(50) NOT NULL, -- Completa, Pendiente
    FOREIGN KEY (ClienteId) REFERENCES Clientes(Id)
);

-- Gestión de proveedores
CREATE TABLE PedidosProveedores (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ProveedorId INT NOT NULL,
    FechaPedido DATETIME NOT NULL DEFAULT GETDATE(),
    TotalPedido DECIMAL(18, 2) NOT NULL,
    FOREIGN KEY (ProveedorId) REFERENCES Proveedores(Id)
);

CREATE TABLE ProductosProveedores (
    Id INT PRIMARY KEY IDENTITY(1,1),
    PedidoId INT NOT NULL,
    ProductoId INT NOT NULL,
    Cantidad INT NOT NULL,
    PrecioUnitario DECIMAL(18, 2) NOT NULL,
    FOREIGN KEY (PedidoId) REFERENCES PedidosProveedores(Id),
    FOREIGN KEY (ProductoId) REFERENCES Productos(Id)
);

--end



for the dboigram code it is:

begin
// Definición de la base de datos para el sistema de administración

Table Usuarios {
  Id integer [primary key]
  Nombre varchar
  Email varchar [unique]
  Clave varchar
  Estado boolean
  FechaCreacion timestamp
}

Table Categorias {
  Id integer [primary key]
  Nombre varchar
  Descripcion varchar
}

Table Proveedores {
  Id integer [primary key]
  Nombre varchar
  Contacto varchar
  Telefono varchar
  Email varchar
}

Table Productos {
  Id integer [primary key]
  Nombre varchar
  Descripcion varchar
  Precio decimal
  Stock integer
  CategoriaId integer
  ProveedorId integer
  FechaCreacion timestamp
}

Table MovimientosInventario {
  Id integer [primary key]
  ProductoId integer
  Cantidad integer
  TipoMovimiento varchar
  FechaMovimiento timestamp
}

Table Clientes {
  Id integer [primary key]
  Nombre varchar
  Email varchar
  Telefono varchar
  Direccion varchar
}

Table Facturas {
  Id integer [primary key]
  ClienteId integer
  Fecha timestamp
  Total decimal
  Estado varchar
}

Table Pagos {
  Id integer [primary key]
  FacturaId integer
  Monto decimal
  FechaPago timestamp
  MetodoPago varchar
}

Table Cuentas {
  Id integer [primary key]
  NombreCuenta varchar
  TipoCuenta varchar
  SaldoActual decimal
}

Table Transacciones {
  Id integer [primary key]
  CuentaId integer
  TipoTransaccion varchar
  Monto decimal
  FechaTransaccion timestamp
  Descripcion varchar
}

Table Departamentos {
  Id integer [primary key]
  Nombre varchar
  Descripcion varchar
}

Table Cargos {
  Id integer [primary key]
  Nombre varchar
  Descripcion varchar
  SueldoBase decimal
}

Table Empleados {
  Id integer [primary key]
  Nombre varchar
  Apellido varchar
  FechaIngreso timestamp
  CargoId integer
  Salario decimal
  DepartamentoId integer
}

Table Nominas {
  Id integer [primary key]
  EmpleadoId integer
  FechaPago timestamp
  Monto decimal
  Descripcion varchar
}

Table Interacciones {
  Id integer [primary key]
  ClienteId integer
  Fecha timestamp
  Descripcion varchar
  TipoInteraccion varchar
}

Table Ventas {
  Id integer [primary key]
  ClienteId integer
  FechaVenta timestamp
  TotalVenta decimal
  Estado varchar
}

Table PedidosProveedores {
  Id integer [primary key]
  ProveedorId integer
  FechaPedido timestamp
  TotalPedido decimal
}

Table ProductosProveedores {
  Id integer [primary key]
  PedidoId integer
  ProductoId integer
  Cantidad integer
  PrecioUnitario decimal
}

Ref: Productos.CategoriaId > Categorias.Id
Ref: Productos.ProveedorId > Proveedores.Id
Ref: MovimientosInventario.ProductoId > Productos.Id
Ref: Facturas.ClienteId > Clientes.Id
Ref: Pagos.FacturaId > Facturas.Id
Ref: Transacciones.CuentaId > Cuentas.Id
Ref: Empleados.CargoId > Cargos.Id
Ref: Empleados.DepartamentoId > Departamentos.Id
Ref: Nominas.EmpleadoId > Empleados.Id
Ref: Interacciones.ClienteId > Clientes.Id
Ref: Ventas.ClienteId > Clientes.Id
Ref: PedidosProveedores.ProveedorId > Proveedores.Id
Ref: ProductosProveedores.PedidoId > PedidosProveedores.Id
Ref: ProductosProveedores.ProductoId > Productos.Id

end
