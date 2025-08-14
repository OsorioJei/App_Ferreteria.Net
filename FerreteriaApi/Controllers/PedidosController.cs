using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FerreteriaApi.Models;

namespace FerreteriaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly FerreteriaDbContext _context;

        public PedidosController(FerreteriaDbContext context)
        {
            _context = context;
        }

        // GET: api/Pedidos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
        {
            var pedidos = await _context.Pedidos.Include(p => p.Cliente).Include(p => p.Producto).ToListAsync();
            foreach (var items in pedidos)
            {
                items.Cliente.Pedidos = null;
                items.Producto.Pedidos = null;
            }

            return pedidos;
           // return await _context.Pedidos.ToListAsync();
        }

        // GET: api/Pedidos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Pedido>> GetPedido(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Producto)
                .FirstOrDefaultAsync(p => p.PedidoId == id);

            if (pedido == null)
            {
                return NotFound();
            }

            if (pedido.Cliente != null && pedido.Producto != null)
           {
                pedido.Cliente.Pedidos = null;
                pedido.Producto.Pedidos = null;
           
           // var pedido = await _context.Pedidos.FindAsync(id);

           // if (pedido == null)
           // {
               // return NotFound();
            }
            return pedido;
        }
        //[HttpGet("PorCliente/{clienteId}")]
        //public async Task<IActionResult> GetPedidosPorCliente(int clienteId)
        //{
        //    // Suponiendo que tienes un DbContext llamado _context
        //    var pedidos = await _context.Pedidos
        //        .Where(p => p.ClienteId == clienteId)
        //        .Select(p => new
        //        {
        //            pedidoId = p.PedidoId,
        //            fechaPedido = p.FechaPedido, // Cambia esto si tienes un campo FechaPedido real
        //            estado = p.Estado
        //        })
        //        .ToListAsync();

        //    return Ok(pedidos);
        //}

        [HttpGet("PorCliente/{clienteId}")]
        public async Task<IActionResult> GetPedidosPorCliente(int clienteId)
        {
            var pedidos = await _context.Pedidos
                .Where(p => p.ClienteId == clienteId)
                .Include(p => p.Producto).Include(p => p.Entregas)
                .Select(p => new
                {
                    pedidoId = p.PedidoId,
                    fechaPedido = p.FechaPedido,
                    estado = p.Estado,
                    productoNombre = p.Producto.Nombre,
                    cantidad = p.CantidadProducto,
                    valorUnitario = p.Producto.Precio,
                    //Observaciones = p.Entregas.Select(e => e.Observaciones).FirstOrDefault(), // Asumiendo que quieres la primera observación de entrega
                    observacion = p.Entregas.Select(e => e.Observaciones),
                })
                .ToListAsync();

            return Ok(pedidos);
        }

        // PUT: api/Pedidos/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPedido(int id, Pedido pedido)
        {
            if (id != pedido.PedidoId)
            {
                return BadRequest();
            }

            _context.Entry(pedido).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PedidoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Pedidos
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Pedido>> PostPedido(Pedido pedido)
        {
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPedido", new { id = pedido.PedidoId }, pedido);
                 
        }

        // DELETE: api/Pedidos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePedido(int id)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null)
            {
                return NotFound();
            }

            _context.Pedidos.Remove(pedido);
            await _context.SaveChangesAsync();

            return NoContent();
        }
      
        private bool PedidoExists(int id)
        {
            return _context.Pedidos.Any(e => e.PedidoId == id);
        }
    }
}
