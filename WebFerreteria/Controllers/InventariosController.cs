using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebFerreteria.Models;

namespace WebFerreteria.Controllers
{
    public class InventariosController : Controller
    {
        private readonly FerreteriaDbContext _context;
        private readonly HttpClient _httpClient;

        private const string ApiUrl = "http://localhost:5137/api/Inventarios"; // Adjust the URL as needed
       // private const string ApiUrl = "https://ferreteriaapi-aqewahhxbhaahahd.centralus-01.azurewebsites.net/api/Inventarios"; // Adjust the URL as needed

        public InventariosController(FerreteriaDbContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        // GET: Inventarios
        public async Task<IActionResult> Index()
        {

            var inventarios = new List<Inventario>();
            var response = await _httpClient.GetAsync(ApiUrl);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                inventarios = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Inventario>>(content);
            }
            //return View(await _context.Inventarios.ToListAsync());
            return View(inventarios);

        }

        // GET: Inventarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var obtenerRol = HttpContext.Session.GetString("rol");
            if (obtenerRol != null && obtenerRol.Equals("empleado", StringComparison.OrdinalIgnoreCase))
            {
                TempData["AlertType"] = "info";
                TempData["AlertMessage"] = "No tienes Permisos";
                return RedirectToAction("Index", "Inventarios");
            }
            var response = await _httpClient.GetAsync(ApiUrl + "/" + id);
            Inventario inventario = null;
            if (response.IsSuccessStatusCode)
            {
                var contenido = await response.Content.ReadAsStringAsync();
                inventario = Newtonsoft.Json.JsonConvert.DeserializeObject<Inventario>(contenido);
            }
            //var inventario = await _context.Inventarios
            //    .FirstOrDefaultAsync(m => m.ProductoId == id);
            if (inventario == null)
            {
                return NotFound();
            }

            return View(inventario);
        }

        // GET: Inventarios/Create
        public IActionResult Create()
        {
            var obtenerRol = HttpContext.Session.GetString("rol");
            if (obtenerRol != null && obtenerRol.Equals("empleado", StringComparison.OrdinalIgnoreCase))
            {
                TempData["AlertType"] = "info";
                TempData["AlertMessage"] = "No tienes Permisos";
                return RedirectToAction("Index", "Inventarios");
            }
            return View();
        }

        // POST: Inventarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductoId,Nombre,Descripcion,Cantidad,Precio,FechaIngreso")] Inventario inventario, IFormFile Imagen)
        {
           
            if (ModelState.IsValid)
            {

                if (Imagen != null && Imagen.Length > 0)
                {
                   
                    using (var ms = new MemoryStream())
                    {
                        await Imagen.CopyToAsync(ms);
                        inventario.Imagen = ms.ToArray();
                    }

                }
                var response = await _httpClient.PostAsJsonAsync(ApiUrl, inventario);
                if (response.IsSuccessStatusCode)
                {
                    TempData["AlertType"] = "success";
                    TempData["AlertMessage"] = "Producto creado exitosamente.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["AlertType"] = "error";
                    TempData["AlertMessage"] = "Error al crear el producto. Inténtalo de nuevo.";
                }
                //_context.Add(inventario);
                //await _context.SaveChangesAsync();
                //return RedirectToAction(nameof(Index));
            }
            return View(inventario);
        }
        //Agrega este método a tu ApiController de Inventario para obtener el precio del producto

        [HttpGet("Producto/{id}")]
        public async Task<IActionResult> GetProducto(int id)
        {
            var response = await _httpClient.GetAsync(ApiUrl + "/" + id);
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var contenido = await response.Content.ReadAsStringAsync();
            return Content(contenido, "application/json");
        }
        // GET: Inventarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var obtenerRol = HttpContext.Session.GetString("rol");
            if (obtenerRol != null && obtenerRol.Equals("empleado", StringComparison.OrdinalIgnoreCase))
            {
                TempData["AlertType"] = "info";
                TempData["AlertMessage"] = "No tienes Permisos";
                return RedirectToAction("Index", "Inventarios");
            }
            var response = await _httpClient.GetAsync(ApiUrl + "/" + id);
            Inventario inventario = null;
            if (response.IsSuccessStatusCode)
            {
                var contenido = await response.Content.ReadAsStringAsync();
                inventario = Newtonsoft.Json.JsonConvert.DeserializeObject<Inventario>(contenido);
            }
            //var inventario = await _context.Inventarios.FindAsync(id);
            if (inventario == null)
            {
                return NotFound();
            }
            return View(inventario);
        }
       
        // POST: Inventarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductoId,Nombre,Descripcion,Cantidad,Precio,FechaIngreso")] Inventario inventario, IFormFile Imagen)
        {
            var productoExistente = await _context.Inventarios.FindAsync(id);
            if (productoExistente == null)
            {
                return NotFound();
            }

            productoExistente.Nombre = inventario.Nombre;
            productoExistente.Descripcion = inventario.Descripcion;
            productoExistente.Cantidad = inventario.Cantidad;
            productoExistente.Precio = inventario.Precio;
            productoExistente.FechaIngreso = inventario.FechaIngreso;

            if (Imagen != null && Imagen.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await Imagen.CopyToAsync(ms);
                    productoExistente.Imagen = ms.ToArray();
                }
            }
            var response = await _httpClient.PutAsJsonAsync(ApiUrl + "/" + id, productoExistente);
            if (response.IsSuccessStatusCode)
            {
                TempData["AlertType"] = "success";
                TempData["AlertMessage"] = "Producto actualizado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["AlertType"] = "error";
                TempData["AlertMessage"] = "Error al actualizar el producto. Inténtalo de nuevo.";
            }
            return View(inventario);
            //await _context.SaveChangesAsync();
            //return RedirectToAction(nameof(Index));
        }

        // GET: Inventarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var obtenerRol = HttpContext.Session.GetString("rol");
            if (obtenerRol != null && obtenerRol.Equals("empleado", StringComparison.OrdinalIgnoreCase))
            {
                TempData["AlertType"] = "info";
                TempData["AlertMessage"] = "No tienes Permisos";
                return RedirectToAction("Index", "Inventarios");
            }
            var response = await _httpClient.GetAsync(ApiUrl + "/" + id);
            Inventario inventario = null;
            if (response.IsSuccessStatusCode)
            {
                var contenido = await response.Content.ReadAsStringAsync();
                inventario = Newtonsoft.Json.JsonConvert.DeserializeObject<Inventario>(contenido);
            }
            //var inventario = await _context.Inventarios
            //    .FirstOrDefaultAsync(m => m.ProductoId == id);
            if (inventario == null)
            {
                return NotFound();
            }

            return View(inventario);
        }

        // POST: Inventarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            //var inventario = await _context.Inventarios.FindAsync(id);
            var response = await _httpClient.DeleteAsync(ApiUrl + "/" + id);
            Inventario inventario = null;
            if (response.IsSuccessStatusCode)
            {
                var contenido = await response.Content.ReadAsStringAsync();
                inventario = Newtonsoft.Json.JsonConvert.DeserializeObject<Inventario>(contenido);
            }
            if (inventario != null)
            {
                return NotFound();
                //_context.Inventarios.Remove(inventario);
            }
            else
            //{
            //    TempData["AlertType"] = "info";
            //    TempData["AlertMessage"] = "No se pudo elimiar el producto";
            //}

                //await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
        }

        private bool InventarioExists(int id)
        {
            return _context.Inventarios.Any(e => e.ProductoId == id);
        }
    }
}
