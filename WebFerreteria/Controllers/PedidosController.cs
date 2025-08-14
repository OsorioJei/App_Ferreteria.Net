using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFerreteria.Models;

namespace WebFerreteria.Controllers
{
    public class PedidosController : Controller
    {
        private readonly FerreteriaDbContext _context;
        private readonly HttpClient _httpClient;

        private const string ApiUrl = "http://localhost:5137/api/Pedidos"; // Adjust the URL as needed
        private const string ApiUrlClientes = "http://localhost:5137/api/Clientes"; // Adjust the URL as needed
        private const string ApiUrlInventarios = "http://localhost:5137/api/Inventarios"; // Adjust the URL as needed

        //private const string ApiUrl = "https://ferreteriaapi-aqewahhxbhaahahd.centralus-01.azurewebsites.net/api/Pedidos"; // Adjust the URL as needed
        //private const string ApiUrlClientes = "https://ferreteriaapi-aqewahhxbhaahahd.centralus-01.azurewebsites.net/api/Clientes"; // Adjust the URL as needed
        //private const string ApiUrlInventarios = "https://ferreteriaapi-aqewahhxbhaahahd.centralus-01.azurewebsites.net/api/Inventarios"; // Adjust the URL as needed

        

        public PedidosController(FerreteriaDbContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        } public async Task CargarDatos()
        {
            List<Cliente> clientes = new List<Cliente>();
            List<Inventario> inventarios = new List<Inventario>();

            var responseClientes = await _httpClient.GetAsync(ApiUrlClientes);
            
                if (responseClientes.IsSuccessStatusCode)
                {
                    var contenido = await responseClientes.Content.ReadAsStringAsync();
                    clientes = JsonConvert.DeserializeObject<List<Cliente>>(contenido);
                }
            var responseInventarios = await _httpClient.GetAsync(ApiUrlInventarios);
            if (responseInventarios.IsSuccessStatusCode)
                {
                    var contenido = await responseInventarios.Content.ReadAsStringAsync();
                    inventarios = JsonConvert.DeserializeObject<List<Inventario>>(contenido);
            }

            ViewData["ClienteId"] = new SelectList ( clientes, "ClienteId", "Nombre");
            ViewData["ProductoId"] = new SelectList( inventarios, "ProductoId", "ProductoId");
        }

        // GET: Pedidos
        public async Task<IActionResult> Index()
        {
            //var ferreteriaDbContext = _context.Pedidos.Include(p => p.Cliente).Include(p => p.Producto);
            var ferreteriaDbContext = new List<Pedido>();
            var respuesta = await _httpClient.GetAsync(ApiUrl);
            if (respuesta.IsSuccessStatusCode)
            {
                var contenido = await respuesta.Content.ReadAsStringAsync();
                 ferreteriaDbContext = JsonConvert.DeserializeObject<List<Pedido>>(contenido);
            }
            CargarDatos();
            return View(ferreteriaDbContext);
            //return View(await ferreteriaDbContext.ToListAsync());
        }
       

        // GET: Pedidos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var response = await _httpClient.GetAsync(ApiUrl + "/" + id);
            Pedido pedido = null;
            if (response.IsSuccessStatusCode)
            {
                var contenido = await response.Content.ReadAsStringAsync();
                pedido = JsonConvert.DeserializeObject<Pedido>(contenido);
            }
            //var pedido = await _context.Pedidos
            //    .Include(p => p.Cliente)
            //    .Include(p => p.Producto)
            //    .FirstOrDefaultAsync(m => m.PedidoId == id);
            if (pedido == null)
            {
                return NotFound();
            }
            CargarDatos();
            return View(pedido);
        }

        // GET: Pedidos/Create
        public IActionResult Create()
        {
            List<Cliente> clientes = new List<Cliente>();
            List<Inventario> inventarios = new List<Inventario>();

            var responseClientes =  _httpClient.GetAsync(ApiUrlClientes);
            responseClientes.Wait();

            if (responseClientes.Result.IsSuccessStatusCode)
            {
                var contenido =  responseClientes.Result.Content.ReadAsStringAsync();
                contenido.Wait();
                clientes = JsonConvert.DeserializeObject<List<Cliente>>(contenido.Result);
            }
            var responseInventarios =  _httpClient.GetAsync(ApiUrlInventarios);
            responseInventarios.Wait();
            if (responseInventarios.Result.IsSuccessStatusCode)
            {
                var contenido =  responseInventarios.Result.Content.ReadAsStringAsync();
                contenido.Wait();
                inventarios = JsonConvert.DeserializeObject<List<Inventario>>(contenido.Result);
            }

            ViewData["ClienteId"] = new SelectList(clientes, "ClienteId", "Nombre");
            ViewData["ProductoId"] = new SelectList(inventarios, "ProductoId", "Nombre");
        
            return View();
        }

        // POST: Pedidos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PedidoId,FechaPedido,Estado,Observaciones,ClienteId,ProductoId,CantidadProducto")] Pedido pedido)
        {
            // 1. Crear el pedido vía API
            var respuesPedido = await _httpClient.PostAsJsonAsync(ApiUrl, pedido);
            if (respuesPedido.IsSuccessStatusCode)
            {
                // 2. Obtener el inventario del producto
                var responseInventario = await _httpClient.GetAsync($"{ApiUrlInventarios}/{pedido.ProductoId}");
                if (responseInventario.IsSuccessStatusCode)
                {
                    var contenido = await responseInventario.Content.ReadAsStringAsync();
                    var inventario = JsonConvert.DeserializeObject<Inventario>(contenido);

                    if (inventario != null && inventario.Cantidad.HasValue && pedido.CantidadProducto.HasValue)
                    {
                        // 3. Actualizar la cantidad
                        inventario.Cantidad -= pedido.CantidadProducto;

                        // 4. Guardar el cambio en el inventario vía API
                        var responseUpdate = await _httpClient.PutAsJsonAsync($"{ApiUrlInventarios}/{inventario.ProductoId}", inventario);
                        if (!responseUpdate.IsSuccessStatusCode)
                        {
                            ModelState.AddModelError(string.Empty, "Error al actualizar el inventario.");
                            CargarDatos();
                            return View(pedido);
                        }
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Error al crear el pedido");
            }

            CargarDatos();
            return View(pedido);
            /// conexion sin funcion de descuento comprar pedido
            //if (ModelState.IsValid)
            //{
            //    var respuesPedido = await _httpClient.PostAsJsonAsync(ApiUrl, pedido);
            //    if (respuesPedido.IsSuccessStatusCode)
            //    {
            //        return RedirectToAction(nameof(Index));
            //    }
            //    else
            //    {
            //        ModelState.AddModelError(string.Empty, " Error al crear el pedido");
            //    }
            //    if (ModelState.IsValid)
            //    {      
            //       _context.Add(pedido);
            //       await _context.SaveChangesAsync();
            //       var inventario = await _context.Inventarios
            //.FirstOrDefaultAsync(i => i.ProductoId == pedido.ProductoId);
            //       if (inventario != null)
            //       {
            //           // Si el producto ya existe en el inventario, actualizar la cantidad
            //           inventario.Cantidad -= pedido.CantidadProducto;
            //           _context.Update(inventario);
            //       }
            //       await _context.SaveChangesAsync();
            //}
            //CargarDatos();

            ////ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "ClienteId", pedido.ClienteId);
            ////ViewData["ProductoId"] = new SelectList(_context.Inventarios, "ProductoId", "ProductoId", pedido.ProductoId);
            //return View(pedido);
        }
        // GET: Pedidos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            //var pedido = await _context.Pedidos.FindAsync(id);
            var responsepedido = await _httpClient.GetAsync(ApiUrl+ "/" + id);
            Pedido pedido = null;
            if (responsepedido.IsSuccessStatusCode)
            {
                var content = await responsepedido.Content.ReadAsStringAsync();
                pedido = JsonConvert.DeserializeObject<Pedido>(content);
            }
            if (pedido == null)
            {
                return NotFound();
            }
            List<Cliente> clientes = new List<Cliente>();
            List<Inventario> inventarios = new List<Inventario>();

            var responseClientes = _httpClient.GetAsync(ApiUrlClientes);
            responseClientes.Wait();

            if (responseClientes.Result.IsSuccessStatusCode)
            {
                var contenido = responseClientes.Result.Content.ReadAsStringAsync();
                contenido.Wait();
                clientes = JsonConvert.DeserializeObject<List<Cliente>>(contenido.Result);
            }
            var responseInventarios = _httpClient.GetAsync(ApiUrlInventarios);
            responseInventarios.Wait();
            if (responseInventarios.Result.IsSuccessStatusCode)
            {
                var contenido = responseInventarios.Result.Content.ReadAsStringAsync();
                contenido.Wait();
                inventarios = JsonConvert.DeserializeObject<List<Inventario>>(contenido.Result);
            }

            ViewData["ClienteId"] = new SelectList(clientes, "ClienteId", "Nombre");
            ViewData["ProductoId"] = new SelectList(inventarios, "ProductoId", "Nombre");
            //ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "Nombre", pedido.ClienteId);
            //ViewData["ProductoId"] = new SelectList(_context.Inventarios, "ProductoId", "Nombre", pedido.ProductoId);
            return View(pedido);
        }

        // POST: Pedidos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PedidoId,FechaPedido,Estado,Observaciones,ClienteId,ProductoId,CantidadProducto")] Pedido pedido)
        {
            if (id != pedido.PedidoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var responsePedido = await _httpClient.PutAsJsonAsync(ApiUrl + "/" + id, pedido);
                if (responsePedido.IsSuccessStatusCode)
                {
                    var content = await responsePedido.Content.ReadAsStringAsync();
                    pedido = JsonConvert.DeserializeObject<Pedido>(content);
                    return RedirectToAction(nameof(Index));

                }
                //try
                //{
                //    _context.Update(pedido);
                //    await _context.SaveChangesAsync();
                //}
                //catch (DbUpdateConcurrencyException)
                //{
                //    if (!PedidoExists(pedido.PedidoId))
                //    {
                //        return NotFound();
                //    }
                //    else
                //    {
                //        throw;
                //    }
                //}
                //return RedirectToAction(nameof(Index));
            }
            CargarDatos();
            //ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "ClienteId", pedido.ClienteId);
            //ViewData["ProductoId"] = new SelectList(_context.Inventarios, "ProductoId", "ProductoId", pedido.ProductoId);
            return View(pedido);
        }

        // GET: Pedidos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var response = await _httpClient.GetAsync(ApiUrl + "/" + id);
            Pedido pedido = null;
            if (response.IsSuccessStatusCode) 
            {
                var content = await response.Content.ReadAsStringAsync();
                pedido = JsonConvert.DeserializeObject<Pedido>(content);
            }

            //var pedido = await _context.Pedidos
            //    .Include(p => p.Cliente)
            //    .Include(p => p.Producto)
            //    .FirstOrDefaultAsync(m => m.PedidoId == id);
            if (pedido == null)
            {
                return NotFound();
            }

            return View(pedido);
        }

        // POST: Pedidos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // var pedido = await _context.Pedidos.FindAsync(id);
            var responseDelete = await _httpClient.DeleteAsync(ApiUrl + "/" + id);
            Pedido pedido = null;
            if (responseDelete.IsSuccessStatusCode) 
            {
                var content = await responseDelete.Content.ReadAsStringAsync();
                pedido = JsonConvert.DeserializeObject<Pedido>(content);
                //return RedirectToAction(nameof(Index));

            }
            if (pedido != null)
            {
                return NotFound();
               // _context.Pedidos.Remove(pedido);
            }
            else
            {
                //ModelState.AddModelError(string.Empty, "error al borra tiene un pedido registrado");
                TempData["AlertType"] = "info";
                TempData["AlertMessage"] = "Este Pedido ya tiene factura registrada ";
            }
            //await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
           // return View(pedido);
        }

        private bool PedidoExists(int id)
        {
            return _context.Pedidos.Any(e => e.PedidoId == id);
        }
    }
}
