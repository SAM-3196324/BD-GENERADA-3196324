IF DB_ID('DB_Avanzada') IS NULL
    CREATE DATABASE DB_Avanzada;
GO

USE DB_Avanzada;
GO

IF OBJECT_ID('dbo.CLIENTES', 'U') IS NULL
BEGIN
    CREATE TABLE CLIENTES(
        id_Cliente int IDENTITY(1,1),
        NombreCliente varchar(40),
        CONSTRAINT PK_cliente PRIMARY KEY(id_Cliente)
    );
END
GO

IF OBJECT_ID('dbo.LIBROS', 'U') IS NULL
BEGIN
    CREATE TABLE LIBROS(
        id_Libro int IDENTITY(1,1),
        NombreLibro varchar(100),
        CONSTRAINT PK_libro PRIMARY KEY(id_Libro)
    );
END
GO

IF OBJECT_ID('dbo.PEDIDOS', 'U') IS NULL
BEGIN
    CREATE TABLE PEDIDOS(
        id_Pedido int IDENTITY(1,1),
        id_Cliente int not null,
        id_Libro int not null,
        CantidadPedido int,
        FechaPedido varchar(70),
        CONSTRAINT PK_Pedido PRIMARY KEY(id_Pedido),
        CONSTRAINT FK_Cliente FOREIGN KEY(id_Cliente) REFERENCES CLIENTES(id_Cliente),
        CONSTRAINT FK_Libro FOREIGN KEY(id_Libro) REFERENCES LIBROS(id_Libro)
    );
END
GO

IF OBJECT_ID('dbo.PEDIDOS', 'U') IS NOT NULL AND COL_LENGTH('dbo.PEDIDOS', 'id_Libro') IS NULL
BEGIN
    ALTER TABLE PEDIDOS ADD id_Libro int NULL;
END
GO

IF OBJECT_ID('dbo.PEDIDOS', 'U') IS NOT NULL AND OBJECT_ID('dbo.FK_Libro', 'F') IS NULL
BEGIN
    ALTER TABLE PEDIDOS WITH NOCHECK
    ADD CONSTRAINT FK_Libro FOREIGN KEY(id_Libro) REFERENCES LIBROS(id_Libro);
END
GO
