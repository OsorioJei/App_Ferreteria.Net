using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFerreteria.Models;

namespace WebFerreteria.Controllers
{
    public class EntregasController : Controller
    {
        private readonly FerreteriaDbContext _context;
        private readonly HttpClient _httpClient;

        private const string ApiUrlentrega = "http://localhost:5137/api/Entregas";
        private const string ApiUrlpedido = "http://localhost:5137/api/Pedidos";
        private const string ApiUrlClientes = "http://localhost:5137/api/Clientes"; // Adjust the URL as needed
       
        //private const string ApiUrlClientes = "https://ferreteriaapi-aqewahhxbhaahahd.centralus-01.azurewebsites.net/api/Clientes"; // Adjust the URL as needed
        //private const string ApiUrlentrega = "https://ferreteriaapi-aqewahhxbhaahahd.centralus-01.azurewebsites.net/api/Entregas";
        //private const string ApiUrlpedido = "https://ferreteriaapi-aqewahhxbhaahahd.centralus-01.azurewebsites.net/api/Pedidos";


        public EntregasController(FerreteriaDbContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }
        // GET: Entregas
        public async Task<IActionResult> Index()
        {

            //var ferreteriaDbContext = _context.Entregas.Include(e => e.Pedido.Cliente);
            var entregas = new List<Entrega>();
            var response = await _httpClient.GetAsync(ApiUrlentrega);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                entregas = JsonConvert.DeserializeObject<List<Entrega>>(content);
                var responsePedido = _httpClient.GetAsync(ApiUrlpedido);
                responsePedido.Wait();

                List<Pedido> pedidos = new List<Pedido>();
                if (responsePedido.Result.IsSuccessStatusCode)
                {
                    var contenido = responsePedido.Result.Content.ReadAsStringAsync();
                    contenido.Wait();
                    pedidos = JsonConvert.DeserializeObject<List<Pedido>>(contenido.Result);
                }
                foreach (var entrega in entregas)
                {
                    entrega.Pedido = pedidos.FirstOrDefault(p => p.PedidoId == entrega.PedidoId);
                }
                }

            
           // ViewData["PedidoId"] = new SelectList(pedido, "PedidoId", "Cliente");
            CargarDatos();
            return View(entregas);
            //return View(await ferreteriaDbContext.ToListAsync());
        }
        public async Task CargarDatos()
        {
            List<Pedido> pedido = new List<Pedido>();
            List<Cliente> clientes = new List<Cliente>();
            var responseClientes = await _httpClient.GetAsync(ApiUrlClientes);

            if (responseClientes.IsSuccessStatusCode)
            {
                var contenido = await responseClientes.Content.ReadAsStringAsync();
                clientes = JsonConvert.DeserializeObject<List<Cliente>>(contenido);
            }

            var responsePedido = await _httpClient.GetAsync(ApiUrlpedido);

            if (responsePedido.IsSuccessStatusCode)
            {
                var contenido = await responsePedido.Content.ReadAsStringAsync();
                pedido = JsonConvert.DeserializeObject<List<Pedido>>(contenido);
            }
            ViewData["PedidoId"] = new SelectList(pedido, "PedidoId", "PedidoId");
            ViewData["ClienteId"] = new SelectList(clientes, "ClienteId", "Nombre");

            //List<Pedido> pedido = new List<Pedido>();

            //var responsePedido = _httpClient.GetAsync(ApiUrlpedido);
            //responsePedido.Wait();
            //if (responsePedido.Result.IsSuccessStatusCode)
            //{
            //    var contenido = responsePedido.Result.Content.ReadAsStringAsync();
            //    contenido.Wait();
            //    pedido = JsonConvert.DeserializeObject<List<Pedido>>(contenido.Result);
            //}
            //ViewData["PedidoId"] = new SelectList(pedido, "PedidoId", "Cliente.Nombre");
        }

        // GET: Entregas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var response = await _httpClient.GetAsync(ApiUrlentrega + "/" + id);
            Entrega entrega = null;
            if (response.IsSuccessStatusCode) 
            {
                var content = await response.Content.ReadAsStringAsync();
                entrega = JsonConvert.DeserializeObject<Entrega>(content);
                var pedidoresponse = await _httpClient.GetAsync(ApiUrlpedido);
                List<Pedido> pedidos = new();
                if (pedidoresponse.IsSuccessStatusCode)
                {
                    var pedidosContenido = await pedidoresponse.Content.ReadAsStringAsync();
                    pedidos = JsonConvert.DeserializeObject<List<Pedido>>(pedidosContenido);
                }

                entrega.Pedido = pedidos.FirstOrDefault(p => p.PedidoId == entrega.PedidoId);

            }

            //var entrega = await _context.Entregas
            //    .Include(e => e.Pedido)
            //    .FirstOrDefaultAsync(m => m.EntregaId == id);
            if (entrega == null)
            {
                return NotFound();
            }
            List<Pedido> pedido = new List<Pedido>();

            var responsePedido = _httpClient.GetAsync(ApiUrlpedido);
            responsePedido.Wait();
            if (responsePedido.Result.IsSuccessStatusCode)
            {
                var contenido = responsePedido.Result.Content.ReadAsStringAsync();
                contenido.Wait();
                pedido = JsonConvert.DeserializeObject<List<Pedido>>(contenido.Result);
            }
            ViewData["PedidoId"] = new SelectList(pedido, "PedidoId", "Nombre");
            return View(entrega);
        }

        // GET: Entregas/Create
        public IActionResult Create()
        {
            //ViewData["PedidoId"] = new SelectList(_context.Clientes, "Nombre", "Nombre");
            //return View();

            List<Pedido> pedido = new List<Pedido>();
            var responsePedido = _httpClient.GetAsync(ApiUrlpedido);
            responsePedido.Wait();

            if (responsePedido.Result.IsSuccessStatusCode)
            {
                var contenido = responsePedido.Result.Content.ReadAsStringAsync();
                contenido.Wait();
                pedido = JsonConvert.DeserializeObject<List<Pedido>>(contenido.Result);
            }

            //List<Cliente> clientes = new List<Cliente>();
            //var responseClientes =  _httpClient.GetAsync(ApiUrlClientes);
            //responseClientes.Wait();
            //if (responseClientes.Result.IsSuccessStatusCode)
            //{
            //    var contenido = responseClientes.Result.Content.ReadAsStringAsync();
            //    contenido.Wait();
            //    clientes = JsonConvert.DeserializeObject<List<Cliente>>(contenido.Result);
            //}
            //ViewData["ClienteId"] = new SelectList(clientes, "ClienteId", "Nombre");
            ViewData["PedidoId"] = new SelectList(pedido, "PedidoId", "Cliente.Nombre");
            
            return View();
        }

        // POST: Entregas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EntregaId,FechaEntrega,Estado,Observaciones,PedidoId")] Entrega entrega)
        {
            if (ModelState.IsValid)
            {
                var respuesEntrega = await _httpClient.PostAsJsonAsync(ApiUrlentrega, entrega);
                if (respuesEntrega.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));

                }
                else
                {
                    ModelState.AddModelError(string.Empty, " Error al crear el pedido");
                }
                //_context.Add(entrega);
                //await _context.SaveChangesAsync();
                //return RedirectToAction(nameof(Index));
            }
            CargarDatos();
            //ViewData["PedidoId"] = new SelectList(_context.Pedidos, "PedidoId", "PedidoId", entrega.PedidoId);
            return View(entrega);
        }

        // GET: Entregas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
           
            if (id == null)
            {
                return NotFound();
            }
            // var entrega = await _context.Entregas.FindAsync(id);
            var response = await _httpClient.GetAsync(ApiUrlentrega + "/" + id);
            Entrega entrega = null;
            if (response.IsSuccessStatusCode) 
            {
                var content = await response.Content.ReadAsStringAsync();
                entrega = JsonConvert.DeserializeObject<Entrega>(content);
            }
            if (entrega == null)
            {
                return NotFound();
            }
            List<Pedido> pedido = new List<Pedido>();

            var responsePedido = _httpClient.GetAsync(ApiUrlpedido);
            responsePedido.Wait();
            if (responsePedido.Result.IsSuccessStatusCode)
            {
                var contenido = responsePedido.Result.Content.ReadAsStringAsync();
                contenido.Wait();
                pedido = JsonConvert.DeserializeObject<List<Pedido>>(contenido.Result);
            }
            ViewData["PedidoId"] = new SelectList(pedido, "PedidoId", "Cliente.Nombre");
            //ViewData["PedidoId"] = new SelectList(_context.Pedidos, "PedidoId", "PedidoId", entrega.PedidoId);
            return View(entrega);
        }

        // POST: Entregas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EntregaId,FechaEntrega,Estado,Observaciones,PedidoId")] Entrega entrega)
        {
            if (id != entrega.EntregaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var responsEntrega = await _httpClient.PutAsJsonAsync(ApiUrlentrega + "/" + id, entrega);
                if (responsEntrega.IsSuccessStatusCode)
                {
                    var content = await responsEntrega.Content.ReadAsStringAsync();
                    entrega = JsonConvert.DeserializeObject<Entrega>(content);
                    return RedirectToAction(nameof(Index));

                }
                //try
                //{
                //    _context.Update(entrega);
                //    await _context.SaveChangesAsync();
                //}
                //catch (DbUpdateConcurrencyException)
                //{
                //    if (!EntregaExists(entrega.EntregaId))
                //    {
                //        return NotFound();
                //    }
                //    else
                //    {
                //        throw;
                //    }
                //}
               // return RedirectToAction(nameof(Index));
            }
            CargarDatos();
            //ViewData["PedidoId"] = new SelectList(_context.Pedidos, "PedidoId", "PedidoId", entrega.PedidoId);
            return View(entrega);
        }

        // GET: Entregas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var response = await _httpClient.GetAsync(ApiUrlentrega + "/" + id);
            Entrega entrega = null;
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                entrega = JsonConvert.DeserializeObject<Entrega>(content);
                var pedidoresponse = await _httpClient.GetAsync(ApiUrlpedido);
                List<Pedido> pedidos = new();
                if (pedidoresponse.IsSuccessStatusCode)
                {
                    var pedidosContenido = await pedidoresponse.Content.ReadAsStringAsync();
                    pedidos = JsonConvert.DeserializeObject<List<Pedido>>(pedidosContenido);
                }

                entrega.Pedido = pedidos.FirstOrDefault(p => p.PedidoId == entrega.PedidoId);
            }
            //var entrega = await _context.Entregas
            //    .Include(e => e.Pedido)
            //    .FirstOrDefaultAsync(m => m.EntregaId == id);
            if (entrega == null)
            {
                return NotFound();
            }

            return View(entrega);
        }

        // POST: Entregas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            //var entrega = await _context.Entregas.FindAsync(id);
            var responseDelete = await _httpClient.DeleteAsync(ApiUrlentrega + "/" + id);
            Entrega entrega = null;
            if (responseDelete.IsSuccessStatusCode)
            {
                var content = await responseDelete.Content.ReadAsStringAsync();
                entrega = JsonConvert.DeserializeObject<Entrega>(content);

                return RedirectToAction(nameof(Index));
            }
            if (entrega != null)
            {
                return NotFound();

                // _context.Entregas.Remove(entrega);
            }
            return View(entrega);

            //await _context.SaveChangesAsync();
            //return RedirectToAction(nameof(Index));
        }

        private bool EntregaExists(int id)
        {
            return _context.Entregas.Any(e => e.EntregaId == id);
        }
    }
}
