using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPIMarket.Models;

namespace WebAPIMarket.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarketController : ControllerBase
    {

        private readonly DbMarketContext _context;

        public MarketController(DbMarketContext context)
        {
            _context = context;
        }

        //Metodo Get para mostrar productos
        [HttpGet("ListarProductos")]
        public async Task<ActionResult<IEnumerable<Producto>>> ListarProducto()
        {
            var productos = await _context.Productos.ToListAsync();
            return Ok(productos);
        }

        //Metodo Get para mostrar clientes
        [HttpGet("ListarClientes")]
        public async Task<ActionResult<IEnumerable<Cliente>>> ListarCliente()
        {
            var clientes = await _context.Clientes.ToListAsync();
            return Ok(clientes);
        }


        //Metodo Get para mostrar ventas
        [HttpGet("ListarVentas")]
        public async Task<ActionResult<IEnumerable<Venta>>> ListarVenta()
        {
            var ventas = await _context.Ventas.ToListAsync();
            return Ok(ventas);
        }

        //Metodo en el que consiste en guardar una nueva venta
        [HttpPost("GuardarVenta")]
        public async Task<ActionResult<Venta>> GuardarVentas(Venta venta)
        {

            var clienteExistente = await _context.Clientes.FindAsync(venta.ClienteId);
            if (clienteExistente == null)
            {
                return BadRequest($"El Cliente con ID {venta.ClienteId} no existe.");
            }

            venta.Fecha = DateTime.Now;
            foreach (var detalle in venta.DetalleVenta)
            {
                var productoEncontrado = await _context.Productos.FindAsync(detalle.ProductoId);

                if (productoEncontrado == null)
                {
                    return BadRequest($"Producto con ID {detalle.ProductoId} no encontrado.");
                }

                if (productoEncontrado.Stock < detalle.Cantidad)
                {
                    return BadRequest($"Stock insuficiente para el producto {productoEncontrado.Nombre}. Stock actual: {productoEncontrado.Stock}");
                }

                productoEncontrado.Stock -= Convert.ToInt32(detalle.Cantidad);
                _context.Productos.Update(productoEncontrado);
            }

                _context.Ventas.Add(venta);
                await _context.SaveChangesAsync();
                return StatusCode(StatusCodes.Status201Created, venta);
            
        }


        [HttpGet("VentasCliente")]
        public async Task<ActionResult<IEnumerable<Venta>>> HistorialVenta(int clienteId)
        {

            var clienteExistente = await _context.Clientes.FindAsync(clienteId);
            if (clienteExistente == null)
            {
                return NotFound($"Cliente con ID {clienteId} no encontrado.");
            }

            var historialVentas = await _context.Ventas
                .Where(v => v.ClienteId == clienteId)
                .Include(v => v.DetalleVenta) 
                .ThenInclude(d => d.Producto) 
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();

            if (historialVentas == null || !historialVentas.Any())
            {
                return NotFound($"No se encontraron ventas para el cliente ID {clienteId}.");
            }

            return Ok(historialVentas);
        }





    }
}
