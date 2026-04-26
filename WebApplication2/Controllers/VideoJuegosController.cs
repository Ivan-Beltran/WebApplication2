using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
namespace WebApplication2.Controllers
{
    public class VideoJuegosController : Controller
    {
        public readonly AppDbContext _context;

        public VideoJuegosController(AppDbContext context)
        {
            _context = context;
        }
        

        public async Task<IActionResult> Index()
        {
            var videojuegos = await _context.VideoJuegos
                .Include(v=>v.Categoria)
                .ToListAsync();
           
            return View(videojuegos);
        }


        public IActionResult BusquedaCategoria(int? categoriaId)
        {
            var juegos = _context.VideoJuegos
                .Include(j => j.Categoria)          // ← Agregar esto para que Categoria.Nombre cargue
                .Where(j => categoriaId == null || j.CategoriaId == categoriaId)
                .ToList();

            ViewBag.Categorias = _context.Categorias.ToList();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("ListaCategoriaJuegos", juegos);  // ← Nombre correcto
            }

            return View(juegos);
        }


        public async Task<IActionResult> JuegosRecientes()
        {
            var juegosRecientes = await _context.VideoJuegos
                .Include(v => v.Categoria)
                .OrderByDescending(v => v.FechaAgregado)
                .Take(5)
                .ToListAsync();

            return View(juegosRecientes);
        }

        public async Task<IActionResult> VerPromociones()
        {
                 var juegosEnOferta = await _context.VideoJuegos
                .Include(v => v.Categoria)
                .Where(v => v.Oferta)
                .ToListAsync();
            return View(juegosEnOferta);
        }

        public async Task<IActionResult> Create(VideoJuego juego, IFormFile? archivoImagen)
        {
            // Mostrar datos recibidos
            Console.WriteLine("Creando VideoJuego: " + juego?.Titulo);
            Console.WriteLine("CategoriaId enviado: " + juego?.CategoriaId);

            var categorias = await _context.Categorias.ToListAsync();
            ViewBag.Categorias = new SelectList(categorias, nameof(Categoria.Id), nameof(Categoria.Nombre));

            // Verificar ModelState
            if (!ModelState.IsValid)
            {
                Console.WriteLine("ModelState inválido. Errores:");

                foreach (var state in ModelState)
                {
                    foreach (var error in state.Value.Errors)
                    {
                        Console.WriteLine($"Campo: {state.Key} | Error: {error.ErrorMessage}");
                    }
                }

                return View(juego);
            }

            // Procesar imagen
            if (archivoImagen != null && archivoImagen.Length > 0)
            {
                var nombreArchivo = Guid.NewGuid().ToString() + Path.GetExtension(archivoImagen.FileName);
                var ruta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/imagenes", nombreArchivo);
                Console.WriteLine("Guardando archivo en: " + ruta);

                using (var stream = new FileStream(ruta, FileMode.Create))
                {
                    await archivoImagen.CopyToAsync(stream);
                }

                juego.Imagen = "/imagenes/" + nombreArchivo;
                Console.WriteLine("Archivo guardado: " + juego.Imagen);
            }

            _context.VideoJuegos.Add(juego);
            await _context.SaveChangesAsync();
            Console.WriteLine("VideoJuego guardado en DB con Id: " + juego.Id);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {

            var categorias = await _context.Categorias.ToListAsync();
            ViewBag.Categorias = new SelectList(categorias, nameof(Categoria.Id), nameof(Categoria.Nombre));

            if (id == null) return NotFound();

            var juego = await _context.VideoJuegos.FindAsync(id);

            if (juego == null) return NotFound();
            return View(juego);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit(int id, VideoJuego juego, IFormFile archivoImagen)
        {
            if (id != juego.Id) return NotFound();

            var juegoDB=await _context.VideoJuegos.FindAsync(id);
            if (juegoDB == null)
            {
                return NotFound();
            }
            ModelState.Remove("archivoImagen");
            ModelState.Remove("Imagen");

            if (ModelState.IsValid)
            {
                juegoDB.Titulo = juego.Titulo;
                juegoDB.Precio = juego.Precio;
                juegoDB.CategoriaId = juego.CategoriaId;
                juegoDB.Descripcion = juego.Descripcion; 
                juegoDB.Oferta = juego.Oferta;
                juegoDB.EdadMinima = juego.EdadMinima;


                if (archivoImagen != null &&  archivoImagen.Length > 0)
                {
                    if (!string.IsNullOrEmpty(juegoDB.Imagen))
                    {
                        var rutaImagenExistente = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", juegoDB.Imagen.TrimStart('/'));
                        if (System.IO.File.Exists(rutaImagenExistente))
                        {
                            System.IO.File.Delete(rutaImagenExistente);
                        }
                    }

                    var nombreArchivo = Guid.NewGuid().ToString() + Path.GetExtension(archivoImagen.FileName);

                    var rutaNueva = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/imagenes", nombreArchivo);

                    using (var stream = new FileStream(rutaNueva, FileMode.Create))
                    {
                        await archivoImagen.CopyToAsync(stream);
                    }

                    juegoDB.Imagen = "/imagenes/" + nombreArchivo;
                }
                

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));


            }
            return View(juegoDB);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var juego = await _context.VideoJuegos.FirstOrDefaultAsync(m => m.Id == id);
            if (juego == null) return NotFound();
            return View(juego);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var juego = await _context.VideoJuegos.FindAsync(id);
            if (juego != null)
            {
                _context.VideoJuegos.Remove(juego);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var juego = await _context.VideoJuegos
                .FirstOrDefaultAsync(m => m.Id == id);

            if (juego == null)
                return NotFound();

            return View(juego);
        }
    }
}
