-- Creo la base de datos que va a usar la aplicación
CREATE DATABASE ReporteCaninoUsmeDB;
GO

-- Me muevo a usar la base de datos recién creada
USE ReporteCaninoUsmeDB;
GO

-- Creo la tabla principal donde se guardan los reportes ciudadanos de perros en condición de calle
CREATE TABLE Reportes (
    Id INT IDENTITY(1,1) PRIMARY KEY, -- Identificador único autoincremental de cada reporte
    Barrio NVARCHAR(100) NOT NULL, -- Barrio de la localidad de Usme donde se vio al animal
    Direccion NVARCHAR(200) NOT NULL, -- Dirección o punto de referencia exacto del avistamiento
    Descripcion NVARCHAR(500) NOT NULL, -- Descripción del animal y observaciones del ciudadano
    ImagenRuta NVARCHAR(300) NULL, -- Ruta relativa donde queda guardada la imagen subida
    FechaReporte DATETIME NOT NULL DEFAULT GETDATE() -- Fecha y hora en que se registró el reporte
);
GO

-- Dejo un índice sobre el barrio porque es el campo por el que más se va a filtrar/consultar
CREATE INDEX IX_Reportes_Barrio ON Reportes(Barrio);
GO

-- Nota: no incluyo INSERT de datos iniciales a propósito, la tabla queda vacía
-- para que el equipo cargue sus propios datos de prueba cuando lo necesite.
