--ddl--
CREATE DATABASE Parcial2Abct;
GO

USE Parcial2Abct;
GO

CREATE LOGIN usrparcial2 WITH PASSWORD = '12345678';
GO

USE Parcial2Abct;
GO

CREATE USER usrparcial2 FOR LOGIN usrparcial2;
GO

ALTER ROLE db_datareader ADD MEMBER usrparcial2;
ALTER ROLE db_datawriter ADD MEMBER usrparcial2;
GO

CREATE TABLE Canal (
    id         INT IDENTITY(1,1) PRIMARY KEY,
    nombre     VARCHAR(50)  NOT NULL,
    frecuencia VARCHAR(20)  NOT NULL,
    estado     SMALLINT     NOT NULL DEFAULT 1
);
GO

CREATE TABLE Programa (
    id           INT IDENTITY(1,1) PRIMARY KEY,
    idCanal      INT           NOT NULL,
    titulo       VARCHAR(100)  NOT NULL,
    descripcion  VARCHAR(250)  NOT NULL,
    duracion     INT           NOT NULL,
    productor    VARCHAR(100)  NOT NULL,
    fechaEstreno DATE          NOT NULL,
    estado       SMALLINT      NOT NULL DEFAULT 1,
    CONSTRAINT FK_Programa_Canal FOREIGN KEY (idCanal) REFERENCES Canal(id)
);
GO

INSERT INTO Canal (nombre, frecuencia, estado) VALUES
    ('Red Uno',      '6.1',   1),
    ('Unitel',       '9.1',   1),
    ('ATB',          '39.1',  1),
    ('Cadena A',     '13.1',  1);
GO

INSERT INTO Programa (idCanal, titulo, descripcion, duracion, productor, fechaEstreno, estado) VALUES
    (1, 'Noticiero Red Uno',   'Informativo nacional de la mañana',    60,  'Red Uno Producciones', '2020-01-05', 1),
    (1, 'Bolivia Trabaja',     'Reportajes sobre emprendimiento',      45,  'Red Uno Producciones', '2021-03-12', 1),
    (2, 'Unitel Noticias',     'Noticias nacionales e internacionales',90,  'Unitel Producciones',  '2019-06-01', 1),
    (3, 'ATB al Día',          'Informativo matutino de ATB',          60,  'ATB Producciones',     '2018-09-15', 1);
GO
