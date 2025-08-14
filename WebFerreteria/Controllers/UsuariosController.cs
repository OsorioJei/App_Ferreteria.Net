using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFerreteria.Models;

namespace WebFerreteria.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly FerreteriaDbContext _context;
        private readonly HttpClient _httpClient;

        private const string ApiUrl = "http://localhost:5137/api/Usuarios"; // Ajusta la URL según sea necesario

        //private const string ApiUrl = "https://ferreteriaapi-aqewahhxbhaahahd.centralus-01.azurewebsites.net/api/Usuarios"; // Ajusta la URL según sea necesario

        public UsuariosController(FerreteriaDbContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }


        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            // Verificar si el usuario tiene el rol "empleado" en la sesión
            var rol = HttpContext.Session.GetString("rol");

            // Validación de sesión y rol
            if (string.IsNullOrEmpty(rol))
            {
                TempData["AlertType1"] = "error";
                TempData["AlertMessage1"] = "Acceso denegado";
                TempData["AlertText1"] = "No has iniciado sesión.";
                return RedirectToAction("Index1", "Usuarios");
            }

            if (rol.Equals("empleado", StringComparison.OrdinalIgnoreCase))
            {
                TempData["AlertType1"] = "warning";
                TempData["AlertMessage1"] = "Acceso denegado";
                TempData["AlertText1"] = "No tienes permisos para ver esta página.";
                return RedirectToAction("Privacy", "Home");
            }

            if (rol.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                TempData["AlertType1"] = "success";
                TempData["AlertMessage1"] = "Datos sensibles";
                TempData["AlertText1"] = "Visualización de usuarios habilitada para administradores.";

                // Llamado a la API para obtener los usuarios

                var response = await _httpClient.GetAsync(ApiUrl);
                if (!response.IsSuccessStatusCode)
                {
                    TempData["AlertType1"] = "error";
                    TempData["AlertMessage1"] = "Error al cargar datos";
                    TempData["AlertText1"] = "No se pudo obtener la lista de usuarios.";
                    return View(new List<Usuario>()); // o redirige si prefieres
                }

                var jsonString = await response.Content.ReadAsStringAsync();
                var usuarios = JsonConvert.DeserializeObject<List<Usuario>>(jsonString);

                return View(usuarios);
            }

            // Si hay otro rol inesperado
            TempData["AlertType1"] = "error";
            TempData["AlertMessage1"] = "Rol no reconocido";
            TempData["AlertText1"] = "Tu rol no tiene permisos para esta acción.";
            return RedirectToAction("Index1", "Usuarios");
        }


        public async Task<IActionResult> Index1()
        {
            var usuarios = new List<Usuario>();
            var respuesta = await _httpClient.GetAsync(ApiUrl);
            if (respuesta.IsSuccessStatusCode)
            {
                var contenido = await respuesta.Content.ReadAsStringAsync();
                usuarios = JsonConvert.DeserializeObject<List<Usuario>>(contenido);
            }
            return View(await _context.Usuarios.ToListAsync());
        }
        [HttpPost]
        public async Task<IActionResult> Usuario(string username, string password, string rol)
        {
            // Validación de datos de entrada
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(rol))
            {
                TempData["AlertType"] = "error";
                TempData["AlertMessage"] = "Campos Vacios";
                //TempData["AlertText"] = "Usuario, Contrasena o rol";
                //return BadRequest("Usuario o contraseña vacíos.");
                return RedirectToAction("Index1", "Usuarios");
            }

            // Intentar obtener el usuario de la base de datos
            //var user = await _context.Usuarios
              //  .FirstOrDefaultAsync(u => u.Nombre == username && u.Contraseña == password && u.Rol == rol);
            var response = await _httpClient.GetAsync(ApiUrl);
            Usuario user = null;
            if (response.IsSuccessStatusCode)
            {
                var contenido = await response.Content.ReadAsStringAsync();
                var usuarios = JsonConvert.DeserializeObject<List<Usuario>>(contenido);
                user = usuarios.FirstOrDefault(u => u.Nombre == username && u.Contraseña == password && u.Rol == rol);
            }

            // Si el usuario existe y la clave es correcta
            if (user == null)
            {
                // Aquí podrías agregar algún tipo de token de autenticación, por ejemplo JWT, para mantener la sesión
                // Redirigir al usuario a la página deseada, por ejemplo a la página de inicio  Suponiendo que "Index" es la acción de la página principal
                // ModelState.AddModelError("", "credenciales invalida");
                TempData["AlertType"] = "error";
                   TempData["AlertMessage"] = "Incorrectos";
                  TempData["AlertText"] = "Usuario, Contrasena o rol";
                   return RedirectToAction("index1", "Usuarios");
            }
            if (user.Activo.HasValue && !user.Activo.Value)
            {
                ModelState.AddModelError("", "este usaurio esta bloqueado");
                Console.WriteLine("este usaurio esta bloqueado");
                TempData["AlertType"] = "info";
                TempData["AlertMessage"] = "Usuario Bloqueado";
                return RedirectToAction(actionName: "index1", controllerName: "Usuarios");


            }
            //else
            //{
            //    TempData["AlertType"] = "error";
            //    TempData["AlertMessage"] = "Usuario y/o Contrasena";
            //    TempData["AlertText"] = "Incorrectos";
            //    return RedirectToAction("index1", "Usuarios");

            //    // Si el usuario no es encontrado o la contraseña es incorrecta
            //}
            //verificar si el usuario es bloqueado

            //guardar datos de sesion   

            // Validar que los valores no sean nulos antes de establecerlos en la sesión
            if (!string.IsNullOrEmpty(user.Nombre) && !string.IsNullOrEmpty(user.Rol))
            {
               
                HttpContext.Session.SetString("username", user.Nombre);
                HttpContext.Session.SetString("rol", user.Rol);

                Console.Write("Datos de sesión establecidos correctamente.", rol);
            }
            else
            {
                Console.WriteLine("El usuario tiene datos incompletos.");

               // return BadRequest("El usuario tiene datos incompletos.");
            }
            TempData["AlertType"] = "success";
            TempData["AlertMessage"] = "Bienvendo";
            TempData["AlertText"] = "Almacen JyD";
            return RedirectToAction(actionName: "Privacy", controllerName: "Home");

        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var usuario = await _context.Usuarios
            //    .FirstOrDefaultAsync(m => m.UsuarioId == id);
            var response = await _httpClient.GetAsync(ApiUrl + "/" + id);
            Usuario usuario = null;
            if (response.IsSuccessStatusCode)
            {
                var contenido = await response.Content.ReadAsStringAsync();
                usuario = JsonConvert.DeserializeObject<Usuario>(contenido);
            }
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // GET: Usuarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Usuarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UsuarioId,Nombre,Correo,Contraseña,Rol,Activo")] Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                //_context.Add(usuario);
                //await _context.SaveChangesAsync();
                var response = await _httpClient.PostAsJsonAsync(ApiUrl, usuario);
                if (response.IsSuccessStatusCode)
                {
                    TempData["AlertType"] = "success";
                    TempData["AlertMessage"] = "Usuario creado correctamente.";
                }
                else
                {
                    TempData["AlertType"] = "error";
                    TempData["AlertMessage"] = "Error al crear el usuario.";
                }
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

           // var usuario = await _context.Usuarios.FindAsync(id);
           var response = await _httpClient.GetAsync(ApiUrl + "/" + id);
            Usuario usuario = null;
            if (response.IsSuccessStatusCode)
            {
                var contenido = await response.Content.ReadAsStringAsync();
                usuario = JsonConvert.DeserializeObject<Usuario>(contenido);
            }
            if (usuario == null)
            {
                return NotFound();
            }
            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UsuarioId,Nombre,Correo,Contraseña,Rol,Activo")] Usuario usuario)
        {
            if (id != usuario.UsuarioId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                //try
                //{
                //    _context.Update(usuario);
                //    await _context.SaveChangesAsync();
                //}
                //catch (DbUpdateConcurrencyException)
                //{
                //    if (!UsuarioExists(usuario.UsuarioId))
                //    {
                //        return NotFound();
                //    }
                //    else
                //    {
                //        throw;
                //    }
                //}
                var response = await _httpClient.PutAsJsonAsync(ApiUrl + "/" + id, usuario);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    usuario = JsonConvert.DeserializeObject<Usuario>(content);
                    TempData["AlertType"] = "success";
                    TempData["AlertMessage"] = "Usuario editado correctamente.";
                    return RedirectToAction(nameof(Index));

                }
                else
                {
                    TempData["AlertType"] = "error";
                    TempData["AlertMessage"] = "Error al editar el usuario.";
                }
            }
            return View(usuario);
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var usuario = await _context.Usuarios
            //    .FirstOrDefaultAsync(m => m.UsuarioId == id);
            var response = await _httpClient.GetAsync(ApiUrl + "/" + id);
            Usuario usuario = null;
            if (response.IsSuccessStatusCode)
            {
                var contenido = await response.Content.ReadAsStringAsync();
                usuario = JsonConvert.DeserializeObject<Usuario>(contenido);
            }
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            //var usuario = await _context.Usuarios.FindAsync(id);
            var response = await _httpClient.DeleteAsync(ApiUrl + "/" + id);
            Usuario usuario = null;
            if (response.IsSuccessStatusCode)
            {
                var contenido = await response.Content.ReadAsStringAsync();
                usuario = JsonConvert.DeserializeObject<Usuario>(contenido);
            }
            if (usuario != null)
            {
                return NotFound();

                //_context.Usuarios.Remove(usuario);
            }

            //await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.UsuarioId == id);
        }
    }
}
