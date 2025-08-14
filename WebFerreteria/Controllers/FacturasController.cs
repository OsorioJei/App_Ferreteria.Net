using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFerreteria.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace WebFerreteria.Controllers
{
    public class FacturasController : Controller
    {
        private readonly FerreteriaDbContext _context;
        private readonly HttpClient _httpClient;

        private const string ApiUrlFacturas = "http://localhost:5137/api/Facturas"; // Adjust the URL as needed
        private const string ApiUrlpedido = "http://localhost:5137/api/Pedidos"; // Adjust the URL as needed
        private const string ApiUrlClientes = "http://localhost:5137/api/Clientes"; // Adjust the URL as needed
        private const string ApiUrlentrega = "http://localhost:5137/api/Entregas";
        private const string ApiUrlpedidoCliente = "http://localhost:5137/api/Pedidos/PorCliente"; // Adjust the URL as needed


        // private const string ApiUrlFacturas = "https://ferreteriaapi-aqewahhxbhaahahd.centralus-01.azurewebsites.net/api/Facturas"; // Adjust the URL as needed
        // private const string ApiUrlpedido = "https://ferreteriaapi-aqewahhxbhaahahd.centralus-01.azurewebsites.net/api/Pedidos"; // Adjust the URL as needed
        // private const string ApiUrlClientes = "https://ferreteriaapi-aqewahhxbhaahahd.centralus-01.azurewebsites.net/api/Clientes"; // Adjust the URL as needed
        // private const string ApiUrlentrega = "https://ferreteriaapi-aqewahhxbhaahahd.centralus-01.azurewebsites.net/api/Entregas";
        // private const string apiUrlProducto = "https:ferreteriaapi-aqewahhxbhaahahd.centralus-01.azurewebsites.net/api/Inventarios";


        public FacturasController(FerreteriaDbContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;

        }
        public async Task CargarDatos()
        {
            List<Pedido> pedido = new List<Pedido>();
            var responsePedido = await _httpClient.GetAsync(ApiUrlpedido);
            if (responsePedido.IsSuccessStatusCode)
            {
                var contenido = await responsePedido.Content.ReadAsStringAsync();
                pedido = JsonConvert.DeserializeObject<List<Pedido>>(contenido);
            }

            List<Entrega> entrega = new List<Entrega>();
            var responseentrega = await _httpClient.GetAsync(ApiUrlentrega);
            if (responseentrega.IsSuccessStatusCode)
            {
                var contenido = await responseentrega.Content.ReadAsStringAsync();
                entrega = JsonConvert.DeserializeObject<List<Entrega>>(contenido);
            }

            List<Cliente> cliente = new List<Cliente>();
            var responseCliente = await _httpClient.GetAsync(ApiUrlClientes);
            if (responseCliente.IsSuccessStatusCode)
            {
                var contenido = await responseCliente.Content.ReadAsStringAsync();
                cliente = JsonConvert.DeserializeObject<List<Cliente>>(contenido);
            }

            ViewData["ClienteId"] = new SelectList(cliente, "ClienteId", "Nombre");
            ViewData["EntregaId"] = new SelectList(entrega, "EntregaId", "Estado");
            ViewData["PedidoId"] = new SelectList(pedido, "PedidoId", "FechaPedido");
        }


        // GET: Facturas
        public async Task<IActionResult> Index()
        {
            var facturas = new List<Factura>();

            var response = await _httpClient.GetAsync(ApiUrlFacturas);
            if (response.IsSuccessStatusCode)
            {
                var contenido = await response.Content.ReadAsStringAsync();
                facturas = JsonConvert.DeserializeObject<List<Factura>>(contenido);

                // Cargar datos relacionados de Clientes, Entregas y Pedidos
                var clientesResponse = await _httpClient.GetAsync(ApiUrlClientes);
                var pedidosResponse = await _httpClient.GetAsync(ApiUrlpedido);
                var entregasResponse = await _httpClient.GetAsync(ApiUrlentrega);

                List<Cliente> clientes = new();
                List<Pedido> pedidos = new();
                List<Entrega> entregas = new();

                if (clientesResponse.IsSuccessStatusCode)
                {
                    var clientesContenido = await clientesResponse.Content.ReadAsStringAsync();
                    clientes = JsonConvert.DeserializeObject<List<Cliente>>(clientesContenido);
                }
                if (pedidosResponse.IsSuccessStatusCode)
                {
                    var pedidosContenido = await pedidosResponse.Content.ReadAsStringAsync();
                    pedidos = JsonConvert.DeserializeObject<List<Pedido>>(pedidosContenido);
                }
                if (entregasResponse.IsSuccessStatusCode)
                {
                    var entregasContenido = await entregasResponse.Content.ReadAsStringAsync();
                    entregas = JsonConvert.DeserializeObject<List<Entrega>>(entregasContenido);
                }

                // Asignar entidades relacionadas a cada factura
                foreach (var factura in facturas)
                {
                    factura.Cliente = clientes.FirstOrDefault(c => c.ClienteId == factura.ClienteId);
                    factura.Pedido = pedidos.FirstOrDefault(p => p.PedidoId == factura.PedidoId);
                    factura.Entrega = entregas.FirstOrDefault(e => e.EntregaId == factura.EntregaId);
                }
            }

            await CargarDatos();
            return View(facturas);
        }

        // GET: Facturas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var response = await _httpClient.GetAsync(ApiUrlFacturas + "/" + id);
            Factura factura = null;
            if (response.IsSuccessStatusCode)
            {
                var contenido = await response.Content.ReadAsStringAsync();
                factura = JsonConvert.DeserializeObject<Factura>(contenido);
                var clientesResponse = await _httpClient.GetAsync(ApiUrlClientes);
                var pedidosResponse = await _httpClient.GetAsync(ApiUrlpedido);
                var entregasResponse = await _httpClient.GetAsync(ApiUrlentrega);

                List<Cliente> clientes = new();
                List<Pedido> pedidos = new();
                List<Entrega> entregas = new();

                if (clientesResponse.IsSuccessStatusCode)
                {
                    var clientesContenido = await clientesResponse.Content.ReadAsStringAsync();
                    clientes = JsonConvert.DeserializeObject<List<Cliente>>(clientesContenido);
                }
                if (pedidosResponse.IsSuccessStatusCode)
                {
                    var pedidosContenido = await pedidosResponse.Content.ReadAsStringAsync();
                    pedidos = JsonConvert.DeserializeObject<List<Pedido>>(pedidosContenido);
                }
                if (entregasResponse.IsSuccessStatusCode)
                {
                    var entregasContenido = await entregasResponse.Content.ReadAsStringAsync();
                    entregas = JsonConvert.DeserializeObject<List<Entrega>>(entregasContenido);
                }

                // Asignar entidades relacionadas a cada factura
                factura.Cliente = clientes.FirstOrDefault(c => c.ClienteId == factura.ClienteId);
                factura.Pedido = pedidos.FirstOrDefault(p => p.PedidoId == factura.PedidoId);
                factura.Entrega = entregas.FirstOrDefault(e => e.EntregaId == factura.EntregaId);

            }

            //var factura = await _context.Facturas
            //    .Include(f => f.Cliente)
            //    .Include(f => f.Entrega)
            //    .Include(f => f.Pedido)
            //    .FirstOrDefaultAsync(m => m.FacturaId == id);
            if (factura == null)
            {
                return NotFound();
            }
            await CargarDatos();
            return View(factura);
        }

        // GET: Facturas/Create
        public async Task<IActionResult> Create()
        {
            // await CargarDatos();
            List<Cliente> cliente = new List<Cliente>();
            var responseCliente = await _httpClient.GetAsync(ApiUrlClientes);
            if (responseCliente.IsSuccessStatusCode)
            {
                var contenido = await responseCliente.Content.ReadAsStringAsync();
                cliente = JsonConvert.DeserializeObject<List<Cliente>>(contenido);
            }
            ViewData["ClienteId"] = new SelectList(cliente, "ClienteId", "Nombre");
            return View();

        }

        // POST: Facturas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FacturaId,FechaFactura,MontoTotal,MetodoPago,PedidoId,ClienteId,EntregaId")] Factura factura)
        {
            if (ModelState.IsValid)
            {

                var respuesFactura = await _httpClient.PostAsJsonAsync(ApiUrlFacturas, factura);
                if (respuesFactura.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));

                }
                else
                {
                    ModelState.AddModelError(string.Empty, " Error al crear el pedido");
                }
                //_context.Add(factura);
                //await _context.SaveChangesAsync();
                //return RedirectToAction(nameof(Index));
            }
            //CargarDatos();
            //ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "ClienteId", factura.ClienteId);
            //ViewData["EntregaId"] = new SelectList(_context.Entregas, "EntregaId", "EntregaId", factura.EntregaId);
            //ViewData["PedidoId"] = new SelectList(_context.Pedidos, "PedidoId", "PedidoId", factura.PedidoId);
            return View(factura);
        }

        [Route("Facturas/GetPedidosPorCliente")]

        public async Task<IActionResult> CargarPCliente(int clienteId) {
            {
                // Llama a la API para obtener los pedidos del cliente seleccionado
                var response = await _httpClient.GetAsync(ApiUrlpedidoCliente + "/" + clienteId);
                if (response.IsSuccessStatusCode)
                {
                    var contenido = await response.Content.ReadAsStringAsync();
                    // Si hay datos, retorna el JSON de los pedidos
                    if (!string.IsNullOrWhiteSpace(contenido) && contenido != "null")
                        return Content(contenido, "application/json");
                }
                // Si no hay datos, retorna un array vacío
                return Content("[]", "application/json");
            }
        }
        // Devuelve un pedido específico en formato JSON
        [HttpGet]
        [Route("Facturas/Pedido/{id}")]
        public async Task<IActionResult> GetPedido(int id)
        {
            var response = await _httpClient.GetAsync($"{ApiUrlpedido}/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var contenido = await response.Content.ReadAsStringAsync();
            return Content(contenido, "application/json");
        }


        // GET: Facturas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var factura = await _context.Facturas.FindAsync(id);
            var response = await _httpClient.GetAsync(ApiUrlFacturas + "/" + id);
            Factura factura = null;
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                factura = JsonConvert.DeserializeObject<Factura>(content);
            }
            if (factura == null)
            {
                return NotFound();
            }
            await CargarDatos();
            // ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "Nombre", factura.ClienteId);
            // ViewData["EntregaId"] = new SelectList(_context.Entregas, "EntregaId", "Observaciones", factura.EntregaId);
            //ViewData["PedidoId"] = new SelectList(_context.Pedidos, "PedidoId", "CantidadProducto", factura.PedidoId);
            return View(factura);
        }

        // POST: Facturas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FacturaId,FechaFactura,MontoTotal,MetodoPago,PedidoId,ClienteId,EntregaId")] Factura factura)
        {
            if (id != factura.FacturaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var response = await _httpClient.PutAsJsonAsync(ApiUrlFacturas + "/" + id, factura);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    factura = JsonConvert.DeserializeObject<Factura>(content);
                    return RedirectToAction(nameof(Index));

                }
                //try
                //{
                //    _context.Update(factura);
                //    await _context.SaveChangesAsync();
                //}
                //catch (DbUpdateConcurrencyException)
                //{
                //    if (!FacturaExists(factura.FacturaId))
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
            // ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "ClienteId", factura.ClienteId);
            // ViewData["EntregaId"] = new SelectList(_context.Entregas, "EntregaId", "EntregaId", factura.EntregaId);
            //ViewData["PedidoId"] = new SelectList(_context.Pedidos, "PedidoId", "PedidoId", factura.PedidoId);
            return View(factura);
        }

        // GET: Facturas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var response = await _httpClient.GetAsync(ApiUrlFacturas + "/" + id);
            Factura factura = null;
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                factura = JsonConvert.DeserializeObject<Factura>(content);
                var clientesResponse = await _httpClient.GetAsync(ApiUrlClientes);
                var pedidosResponse = await _httpClient.GetAsync(ApiUrlpedido);
                var entregasResponse = await _httpClient.GetAsync(ApiUrlentrega);

                List<Cliente> clientes = new();
                List<Pedido> pedidos = new();
                List<Entrega> entregas = new();

                if (clientesResponse.IsSuccessStatusCode)
                {
                    var clientesContenido = await clientesResponse.Content.ReadAsStringAsync();
                    clientes = JsonConvert.DeserializeObject<List<Cliente>>(clientesContenido);
                }
                if (pedidosResponse.IsSuccessStatusCode)
                {
                    var pedidosContenido = await pedidosResponse.Content.ReadAsStringAsync();
                    pedidos = JsonConvert.DeserializeObject<List<Pedido>>(pedidosContenido);
                }
                if (entregasResponse.IsSuccessStatusCode)
                {
                    var entregasContenido = await entregasResponse.Content.ReadAsStringAsync();
                    entregas = JsonConvert.DeserializeObject<List<Entrega>>(entregasContenido);
                }

                // Asignar entidades relacionadas a cada factura
                factura.Cliente = clientes.FirstOrDefault(c => c.ClienteId == factura.ClienteId);
                factura.Pedido = pedidos.FirstOrDefault(p => p.PedidoId == factura.PedidoId);
                factura.Entrega = entregas.FirstOrDefault(e => e.EntregaId == factura.EntregaId);
            }
            //var factura = await _context.Facturas
            //    .Include(f => f.Cliente)
            //    .Include(f => f.Entrega)
            //    .Include(f => f.Pedido)
            //    .FirstOrDefaultAsync(m => m.FacturaId == id);
            if (factura == null)
            {
                return NotFound();
            }

            return View(factura);
        }

        // POST: Facturas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            //var factura = await _context.Facturas.FindAsync(id);
            var responseDelete = await _httpClient.DeleteAsync(ApiUrlFacturas + "/" + id);
            Factura factura = null;
            if (responseDelete.IsSuccessStatusCode)
            {
                var content = await responseDelete.Content.ReadAsStringAsync();
                factura = JsonConvert.DeserializeObject<Factura>(content);
                return RedirectToAction(nameof(Index));

            }
            if (factura != null)
            {
                return NotFound();

                // _context.Facturas.Remove(factura);
            }
            return View(factura);
            //await _context.SaveChangesAsync();
            //return RedirectToAction(nameof(Index));
        }

        //[HttpGet]
        //public async Task<IActionResult> DescargarFactura(int facturaId)
        //{
        //    // Buscar los datos de la factura
        //    var factura = await _context.Facturas
        //        .Include(f => f.Cliente)
        //        .Include(f => f.Pedido)
        //        .ThenInclude(p => p.Producto)
        //        .FirstOrDefaultAsync(f => f.FacturaId == facturaId);

        //    if (factura == null)
        //    {
        //        return NotFound();
        //    }

        //    using (var ms = new MemoryStream())
        //    {
        //        // Crear documento PDF
        //        Document document = new Document();
        //        PdfWriter.GetInstance(document, ms);
        //        document.Open();

        //        // Encabezado
        //        document.Add(new Paragraph("Factura del Cliente"));
        //        document.Add(new Paragraph("Almacén J&D"));
        //        document.Add(new Paragraph($"Fecha: {DateTime.Now.ToShortDateString()}"));
        //        document.Add(new Paragraph("------------------------------------------------------"));

        //        // Información del cliente
        //        document.Add(new Paragraph($"Cliente: {factura.Cliente.Nombre}"));
        //        document.Add(new Paragraph($"Método de Pago: {factura.MetodoPago}"));
        //        document.Add(new Paragraph("------------------------------------------------------"));

        //        // Información del pedido
        //        document.Add(new Paragraph($"Producto: {factura.Pedido.Producto.Nombre}"));
        //        document.Add(new Paragraph($"Cantidad: {factura.Pedido.CantidadProducto}"));
        //        document.Add(new Paragraph($"Valor Unitario: ${factura.Pedido.Producto.Precio}"));
        //        document.Add(new Paragraph("------------------------------------------------------"));

        //        // Total
        //        document.Add(new Paragraph($"Monto Total: ${factura.MontoTotal}"));

        //        document.Close();

        //        byte[] byteInfo = ms.ToArray();
        //        return File(byteInfo, "application/pdf", $"Factura_{factura.FacturaId}.pdf");
        //    }
            [HttpGet]

            public async Task<IActionResult> DescargarFactura(int facturaId)
            {
                var factura = await _context.Facturas
                    .Include(f => f.Cliente)
                    .Include(f => f.Pedido)
                        .ThenInclude(p => p.Producto)
                    .FirstOrDefaultAsync(f => f.FacturaId == facturaId);

                if (factura == null)
                {
                    return NotFound();
                }

                using (var ms = new MemoryStream())
                {
                    Document doc = new Document(PageSize.A4, 50, 50, 50, 50);
                    PdfWriter.GetInstance(doc, ms);
                    doc.Open();

                    // === LOGO ===
                    string logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imagenes", "logo.png");
                    if (System.IO.File.Exists(logoPath))
                    {
                        iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(logoPath);
                        logo.ScaleAbsolute(100f, 50f); // Tamaño del logo
                        logo.Alignment = Element.ALIGN_LEFT;
                        doc.Add(logo);
                    }

                    // Replace the problematic line with the following corrected code:
                    var titulo = new Paragraph("Factura de Compra", new Font(Font.HELVETICA, 16, Font.BOLD));
                    titulo.Alignment = Element.ALIGN_CENTER;
                    doc.Add(titulo);

                    doc.Add(new Paragraph($"Fecha de emisión: {DateTime.Now.ToShortDateString()}", FontFactory.GetFont("Arial", 12)));
                    doc.Add(new Paragraph($"Cliente: {factura.Cliente.Nombre}", FontFactory.GetFont("Arial", 12)));
                    doc.Add(new Paragraph($"Método de Pago: {factura.MetodoPago}", FontFactory.GetFont("Arial", 12)));
                    doc.Add(new Paragraph(" ")); // Espacio

                    // === TABLA DE PRODUCTOS ===
                    PdfPTable tabla = new PdfPTable(4); // 4 columnas
                    tabla.WidthPercentage = 100;
                    tabla.SetWidths(new float[] { 40f, 20f, 20f, 20f });

                    // Encabezados
                    tabla.AddCell("Producto");
                    tabla.AddCell("Cantidad");
                    tabla.AddCell("Valor Unitario");
                    tabla.AddCell("Subtotal");

                    // Fila de datos
                    tabla.AddCell(factura.Pedido.Producto.Nombre);
                    tabla.AddCell(factura.Pedido.CantidadProducto.ToString());
                    tabla.AddCell($"${factura.Pedido.Producto.Precio:F2}");
                    float subtotal = (float)(factura.Pedido.CantidadProducto * factura.Pedido.Producto.Precio);
                    tabla.AddCell($"${subtotal:F2}");

                    doc.Add(tabla);

                    // === TOTAL ===
                    doc.Add(new Paragraph(" "));
                    doc.Add(new Paragraph($"Monto Total: ${factura.MontoTotal:F2}", FontFactory.GetFont("Arial", 12, Font.BOLD)));

                    doc.Close();

                    byte[] byteInfo = ms.ToArray();
                    return File(byteInfo, "application/pdf", $"Factura_{factura.FacturaId}.pdf");
                }

            }
       

        private bool FacturaExists(int id)
        {
            return _context.Facturas.Any(e => e.FacturaId == id);
        }
    }

}


