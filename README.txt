Sistema de Gestión de Mercado

Este proyecto es una solución de Visual Studio que implementa un sistema de gestión de inventario y ventas. La solución está dividida en dos proyectos principales: un Backend API (WebAPIMarket) y un Frontend Web MVC (WebSiteMarket) que consume dicha API.

Tecnologías Utilizadas
Lenguaje: C#
Framework: ASP.NET Core MVC & Web API (.NET 9.0)
Base de Datos: SQL Server (a través de Entity Framework Core)
Frontend: HTML, CSS (Bootstrap), JavaScript (Axios)
Herramientas: Visual Studio.

Configuración de la Base de Datos (Proyecto WebAPIMarket)
Abre la solución en Visual Studio. En el proyecto WebAPIMarket, actualiza la cadena de conexión en appsettings.json para que apunte a tu instancia de SQL Server.

Configuración de Puertos
Asegúrate de que los puertos de ambos proyectos coincidan con los configurados en el código:
API (WebAPIMarket): Configurado para ejecutarse en https://localhost:44305.
MVC (WebSiteMarket): Configurado para consumir la API en esa dirección base dentro del archivo MarketController.cs.

Aplicación Web MVC (WebSiteMarket)
Ruta					            Descripción
/Market/Index				        Listado de productos disponibles.
/Market/RegistrarVenta			    Interfaz para registrar una nueva venta (carrito de compras).
/Market/BuscarHistorial			    Formulario para buscar el historial de ventas por cliente.
/Market/HistorialVentas?clienteId=1	Muestra el historial de ventas para un cliente específico.


API Backend (WebAPIMarket)
Método	Endpoint					            Descripción
GET	/api/Market/ListarProductos			        Obtiene todos los productos.
GET	/api/Market/ListarClientes			        Obtiene todos los clientes.
POST	/api/Market/GuardarVenta			    Registra una venta, sus detalles y actualiza el stock.
GET	/api/Market/VentasCliente?clienteId={id}	Obtiene el historial de ventas de un cliente específico.

Nota. Agrege todo el proyecto completo en un comprimido en caso de perdida de algun archivo en GitHub.


