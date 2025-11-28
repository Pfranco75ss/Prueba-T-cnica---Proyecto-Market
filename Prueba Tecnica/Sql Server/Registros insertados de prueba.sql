--Insercion de registros de prueba
INSERT INTO Clientes VALUES ('Juan Carlos','juan.sanchez@gmail.com');
INSERT INTO Clientes VALUES ('Amelia Izquierdo','amelia.izquierdo@gmail.com');
INSERT INTO Clientes VALUES ('Luis Querano','luis.querano@gmail.com');
INSERT INTO Clientes VALUES ('Angel Canon','angel.canon@gmail.com');

INSERT INTO Ventas VALUES (GETDATE(),1);
INSERT INTO Ventas VALUES (GETDATE(),2);

INSERT INTO Productos VALUES ('Lapiz',1.20,20);
INSERT INTO Productos VALUES ('Cuaderno',1.10,20);
INSERT INTO Productos VALUES ('Borrador',0.50,20);
INSERT INTO Productos VALUES ('Sacapuntas',1,20);

INSERT INTO DetalleVenta VALUES (1,1,5,6);
INSERT INTO DetalleVenta VALUES (1,3,6,3);
INSERT INTO DetalleVenta VALUES (2,1,5,6);
INSERT INTO DetalleVenta VALUES (2,2,5,5.5);