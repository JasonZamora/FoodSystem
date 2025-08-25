DROP DATABASE FoodDB;

CREATE DATABASE FoodDB

USE FoodDB
/*----------------CREACION DE TABLAS--------------------*/

CREATE TABLE CLIENTE(
ClienteID INT PRIMARY KEY IDENTITY (1,1),
Nombre VARCHAR(100)NOT NULL,
Apellido VARCHAR(100) ,
Correo VARCHAR (100) NOT NULL,
Contraseña VARCHAR(500) NOT NULL
)

CREATE TABLE ADMINISTRADOR (
    AdministradorID INT PRIMARY KEY, 
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    Correo NVARCHAR(150) UNIQUE NOT NULL,
    Contraseña NVARCHAR(200) NOT NULL
);


CREATE TABLE PRODUCTO (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Categoria NVARCHAR(100),
    Precio DECIMAL(10,2) NOT NULL
);

CREATE TABLE OFERTA (
    Ofertaid INT IDENTITY(1,1) PRIMARY KEY,
    Producto NVARCHAR(150) NOT NULL,
    Descripcion NVARCHAR(250)
);


CREATE TABLE ANUNCIO (
    AnuncioID INT IDENTITY(1,1) PRIMARY KEY,
    Clientid INT NOT NULL,
    Ofertaid INT NOT NULL,
    FOREIGN KEY (Clientid) REFERENCES CLIENTE(ClienteID),
    FOREIGN KEY (Ofertaid) REFERENCES OFERTA(Ofertaid)
);


CREATE TABLE COMPRA (
    CompraID INT IDENTITY(1,1) PRIMARY KEY,
    ClientID INT NOT NULL,
    ProductID INT NOT NULL,
    Cantidad INT NOT NULL,
    Total DECIMAL(10,2) NOT NULL,
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (Clientid) REFERENCES CLIENTE(ClienteID),
    FOREIGN KEY (Productid) REFERENCES PRODUCTO(ProductID)
);

/*CREACION STOREGE PROCEDURE*/


--SP CREAR CLIENTE
CREATE PROC sp_RegistroUsario(
@Nombre VARCHAR(100),
@Apellido VARCHAR(100),
@Correo  VARCHAR(100),
@Contraseña VARCHAR(500),
@status BIT OUTPUT,
@msg VARCHAR(100) OUTPUT
) AS
BEGIN
	IF(NOT EXISTS(SELECT * FROM CLIENTE WHERE Correo = @Correo))
	BEGIN
		INSERT INTO CLIENTE (Nombre, Apellido, Correo, Contraseña) VALUES (@Nombre, @Apellido, @Correo, @Contraseña);
		SET @msg = 'Registrado correctamente'
		SET @status = 1
	END
	ELSE BEGIN
		SET @msg = 'Usuario existente'
		SET @status = 0
	END
END

--SP Validar usuario CLIENTE
CREATE PROC sp_ValidarUsuario(
@Correo VARCHAR(100),
@Contraseña VARCHAR (100)
)AS
BEGIN
	IF(EXISTS(SELECT * FROM CLIENTE WHERE Correo=@Correo AND Contraseña=@Contraseña))
		SELECT ClienteID FROM CLIENTE WHERE  Correo=@Correo AND Contraseña=@Contraseña
	ELSE
		SELECT '0'
END




/*PRUEBA DE SP*/

DECLARE @status BIT, 
        @msg VARCHAR(100);
EXEC sp_RegistroUsario 
    @Nombre = 'Jason', 
    @Apellido = 'Girón', 
    @Correo = 'jason@gmail.com', 
    @Contraseña = '5bc2d5b91d3fdef6cd5251e4a537284b8d1993d59d1e7bb49293836ef8d3e932',
	@status = @status OUTPUT, 
    @msg = @msg OUTPUT;
	--landivar


EXEC sp_ValidarUsuario
	@Correo ='jason@gmail.com',
	@Contraseña ='5bc2d5b91d3fdef6cd5251e4a537284b8d1993d59d1e7bb49293836ef8d3e932'

	