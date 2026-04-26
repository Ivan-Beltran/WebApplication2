using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System.Security.Cryptography;
using System.Text;
using WebApplication2.Data;
using WebApplication2.Filtros;
using WebApplication2.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace WebApplication2.Controllers
{
    public class AccountController : Controller
    {
      
            private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(Login model)
        { 

            var  user= _context.Usuarios.FirstOrDefault(u=> u.Correo==model.Correo);

            if (user!=null)
            {
                string saltedPassword = user.Salt + model.Password ; // Aquí deberías obtener la contraseña hasheada y salteada de tu base de datos

                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] inputBytes=Encoding.Unicode.GetBytes(saltedPassword);
                    byte[] hashBytes=sha256.ComputeHash(inputBytes);
                    Console.WriteLine("Salt DB:"+ user.Salt);
                    Console.WriteLine("Password ingresada: " + model.Password);
                    Console.WriteLine("salted:" + (user.Salt + model.Password));

                    Console.WriteLine("Hash calculado: " + Convert.ToBase64String(hashBytes));
                    Console.WriteLine("Hash almacenado: " + Convert.ToBase64String(user.Password));

                    if (hashBytes.SequenceEqual(user.Password))
                    {
                        HttpContext.Session.SetString("usuario",user.Nombre);
                        HttpContext.Session.SetInt32("usuarioId", user.Id);
                        return RedirectToAction("Dashboard", "Account");
                    }
                }
            }
            ViewBag.Error = "Correo o contraseña incorrectos";
            return View();

        }

        // GET: AccountController/Dashboar
        [SessionAuthorize]
        public ActionResult Dashboard()
        {

            ViewBag.Categorias = new SelectList(_context.Categorias, "Id", "Nombre");

            return View();
        }

       

        public IActionResult ObtenerDatos(int? categoria)
        {
            var query= from v in _context.VideoJuegos
                       join c in _context.Categorias
                       on v.CategoriaId equals c.Id
                       select new { CategoriaId = c.Id, Categoria=c.Nombre };
            if(categoria.HasValue)
            {
                query = query.Where(x => x.CategoriaId == categoria);
            }

            var data = query
                .GroupBy(x => x.Categoria)
                .Select(g => new
                {
                    Categoria = g.Key,
                    Total = g.Count()
                }).ToList();

            return Json(data);
        }

        public async Task<IActionResult> DetalleVentas(DateTime? desde,DateTime? hasta, int pagina=1)
        {
            int paginador = 30;

            var query = _context.DetalleCompra
                .Include(d => d.Compra)
                .ThenInclude(c => c.Usuario)
                .Include(d => d.VideoJuego) // o Videojuegos navegación
                .AsQueryable();

            if (desde.HasValue)
            {
                query=query.Where(d => d.FechaHoraTransaccion>=desde.Value);
            }

            if (hasta.HasValue)
            {
                query=query.Where(d => d.FechaHoraTransaccion<=hasta.Value);
            }

            var totalregistros = await query.CountAsync(); 

            var datos= await query
                .OrderByDescending(d => d.FechaHoraTransaccion)
                .Skip((pagina - 1) * paginador)
                .Take(paginador)
                .Select(d => new VentaViewModel
                {
                    Id = d.Id,
                    FechaCompra = d.FechaHoraTransaccion,
                    Videojuegos = d.VideoJuego.Titulo,
                    Cantidad = d.Cantidad,
                    Total = d.Total,
                    EstadoCompra = d.EstadoCompra,
                    FechaHoraTransaccion = d.FechaHoraTransaccion,
                    CodigoTransaccion = d.CodigoTransaccion
                })
                .ToListAsync();

            ViewBag.TotalPaginas = (int)Math.Ceiling((double)totalregistros / paginador);
            ViewBag.PaginaActual = pagina;
            ViewBag.Desde = desde;
            ViewBag.Hasta = hasta;
            return View(datos);
        }

        // GET: AccountController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AccountController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AccountController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AccountController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AccountController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AccountController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        
    }
}
