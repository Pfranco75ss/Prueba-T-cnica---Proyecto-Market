
--Consultas
Select * from Clientes;
Select * from Productos;

Select * from Ventas;
Select * from DetalleVenta;


--Total vendido por cliente 
Select		SUM(DV.PrecioUnitario) Total_Vendido, c.Nombre
from		DetalleVenta DV
INNER JOIN	Ventas V on DV.Ventaid = V.Id
INNER JOIN	Clientes C on V.ClienteId = C.Id
Group by	c.Nombre;

--Total vendido por cliente y producto
Select		DV.PrecioUnitario Total_Vendido, P.Nombre, DV.Cantidad, c.Nombre
from		DetalleVenta DV
INNER JOIN	Ventas V on DV.Ventaid = V.Id
INNER JOIN	Clientes C on V.ClienteId = C.Id
INNER JOIN	Productos P on DV.ProductoId = P.Id
Group by	DV.Cantidad, DV.PrecioUnitario, c.Nombre, P.Nombre;

-- Productos mas vendidos
Select		TOP 3 P.Nombre, SUM(DV.Cantidad) Cantidad_Vendida
from		DetalleVenta DV
INNER JOIN	Productos P on DV.ProductoId = P.Id
Group by	P.Nombre
Order by	Cantidad_Vendida DESC;

--Stock Actual
Select	Nombre, Stock	
from	Productos;

















