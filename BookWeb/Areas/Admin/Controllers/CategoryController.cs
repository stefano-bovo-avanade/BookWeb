using BookWeb.Models.Models;
using BookWeb.Models.ViewModels;
using BookWeb.Service.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace BookWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<CategoryController> _logger;

        private const string ControllerName = nameof(CategoryController);

        public CategoryController(
            ApplicationDbContext db,
            ILogger<CategoryController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "START | Controller: {Controller} | Method: {Method}",
                ControllerName,
                nameof(Index));

            try
            {
                var categoryList = await _db.Categories.ToListAsync();

                var viewModel = new CategoryVM
                {
                    CategoryList = categoryList,

                    CategorySelectList = await _db.Categories
                        .Select(c => new SelectListItem
                        {
                            Text = c.Name,
                            Value = c.Id.ToString()
                        })
                        .ToListAsync(),

                    Product = new Product()
                };

                _logger.LogInformation(
                    "Categorie recuperate | Controller: {Controller} | Method: {Method} | Count: {Count}",
                    ControllerName,
                    nameof(Index),
                    categoryList.Count);

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "ERROR | Controller: {Controller} | Method: {Method}",
                    ControllerName,
                    nameof(Index));

                throw;
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "END | Controller: {Controller} | Method: {Method} | Duration: {Duration} ms",
                    ControllerName,
                    nameof(Index),
                    stopwatch.ElapsedMilliseconds);
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "START | Controller: {Controller} | Method: {Method}",
                ControllerName,
                nameof(Create));

            try
            {
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "ERROR | Controller: {Controller} | Method: {Method}",
                    ControllerName,
                    nameof(Create));

                throw;
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "END | Controller: {Controller} | Method: {Method} | Duration: {Duration} ms",
                    ControllerName,
                    nameof(Create),
                    stopwatch.ElapsedMilliseconds);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "START | Controller: {Controller} | Method: {Method}",
                ControllerName,
                nameof(Create));

            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning(
                        "WARNING | Controller: {Controller} | Method: {Method} | Motivo: dati categoria non validi",
                        ControllerName,
                        nameof(Create));

                    return View(category);
                }

                await _db.Categories.AddAsync(category);
                await _db.SaveChangesAsync();

                _logger.LogInformation(
                    "Categoria creata correttamente | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId}",
                    ControllerName,
                    nameof(Create),
                    category.Id);

                TempData["Success"] = "Categoria creata correttamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "ERROR | Controller: {Controller} | Method: {Method}",
                    ControllerName,
                    nameof(Create));

                throw;
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "END | Controller: {Controller} | Method: {Method} | Duration: {Duration} ms",
                    ControllerName,
                    nameof(Create),
                    stopwatch.ElapsedMilliseconds);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "START | Controller: {Controller} | Method: {Method}",
                ControllerName,
                nameof(Edit));

            try
            {
                if (id == null || id <= 0)
                {
                    _logger.LogWarning(
                        "WARNING | Controller: {Controller} | Method: {Method} | Motivo: CategoryId non valido | CategoryId: {CategoryId}",
                        ControllerName,
                        nameof(Edit),
                        id);

                    return NotFound();
                }

                var category = await _db.Categories.FindAsync(id);

                if (category == null)
                {
                    _logger.LogWarning(
                        "WARNING | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId} | Motivo: categoria non trovata",
                        ControllerName,
                        nameof(Edit),
                        id);

                    return NotFound();
                }

                return View(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "ERROR | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId}",
                    ControllerName,
                    nameof(Edit),
                    id);

                throw;
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "END | Controller: {Controller} | Method: {Method} | Duration: {Duration} ms",
                    ControllerName,
                    nameof(Edit),
                    stopwatch.ElapsedMilliseconds);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Category category)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "START | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId}",
                ControllerName,
                nameof(Edit),
                category.Id);

            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning(
                        "WARNING | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId} | Motivo: dati non validi",
                        ControllerName,
                        nameof(Edit),
                        category.Id);

                    return View(category);
                }

                var categoryFromDb =
                    await _db.Categories.FindAsync(category.Id);

                if (categoryFromDb == null)
                {
                    _logger.LogWarning(
                        "WARNING | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId} | Motivo: categoria non trovata",
                        ControllerName,
                        nameof(Edit),
                        category.Id);

                    return NotFound();
                }

                categoryFromDb.Name = category.Name;
                categoryFromDb.DisplayOrder = category.DisplayOrder;

                await _db.SaveChangesAsync();

                _logger.LogInformation(
                    "Categoria aggiornata correttamente | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId}",
                    ControllerName,
                    nameof(Edit),
                    categoryFromDb.Id);

                TempData["Success"] =
                    "Categoria aggiornata correttamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "ERROR | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId}",
                    ControllerName,
                    nameof(Edit),
                    category.Id);

                throw;
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "END | Controller: {Controller} | Method: {Method} | Duration: {Duration} ms",
                    ControllerName,
                    nameof(Edit),
                    stopwatch.ElapsedMilliseconds);
            }
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "START | Controller: {Controller} | Method: {Method}",
                ControllerName,
                nameof(Delete));

            try
            {
                if (id == null || id <= 0)
                {
                    _logger.LogWarning(
                        "WARNING | Controller: {Controller} | Method: {Method} | Motivo: CategoryId non valido | CategoryId: {CategoryId}",
                        ControllerName,
                        nameof(Delete),
                        id);

                    return NotFound();
                }

                var category = await _db.Categories.FindAsync(id);

                if (category == null)
                {
                    _logger.LogWarning(
                        "WARNING | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId} | Motivo: categoria non trovata",
                        ControllerName,
                        nameof(Delete),
                        id);

                    return NotFound();
                }

                return View(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "ERROR | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId}",
                    ControllerName,
                    nameof(Delete),
                    id);

                throw;
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "END | Controller: {Controller} | Method: {Method} | Duration: {Duration} ms",
                    ControllerName,
                    nameof(Delete),
                    stopwatch.ElapsedMilliseconds);
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePOST(int? id)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "START | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId}",
                ControllerName,
                nameof(DeletePOST),
                id);

            try
            {
                if (id == null || id <= 0)
                {
                    _logger.LogWarning(
                        "WARNING | Controller: {Controller} | Method: {Method} | Motivo: CategoryId non valido | CategoryId: {CategoryId}",
                        ControllerName,
                        nameof(DeletePOST),
                        id);

                    return NotFound();
                }

                var category = await _db.Categories.FindAsync(id);

                if (category == null)
                {
                    _logger.LogWarning(
                        "WARNING | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId} | Motivo: categoria non trovata",
                        ControllerName,
                        nameof(DeletePOST),
                        id);

                    return NotFound();
                }

                _db.Categories.Remove(category);
                await _db.SaveChangesAsync();

                _logger.LogInformation(
                    "Categoria eliminata correttamente | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId}",
                    ControllerName,
                    nameof(DeletePOST),
                    id);

                TempData["Success"] =
                    "Categoria eliminata correttamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "ERROR | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId}",
                    ControllerName,
                    nameof(DeletePOST),
                    id);

                throw;
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "END | Controller: {Controller} | Method: {Method} | Duration: {Duration} ms",
                    ControllerName,
                    nameof(DeletePOST),
                    stopwatch.ElapsedMilliseconds);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetProductByCategoryId(int categoryId)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "START | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId}",
                ControllerName,
                nameof(GetProductByCategoryId),
                categoryId);

            try
            {
                if (categoryId <= 0)
                {
                    _logger.LogWarning(
                        "WARNING | Controller: {Controller} | Method: {Method} | Motivo: CategoryId non valido | CategoryId: {CategoryId}",
                        ControllerName,
                        nameof(GetProductByCategoryId),
                        categoryId);

                    return BadRequest();
                }

                var categoryExists = await _db.Categories
                    .AnyAsync(c => c.Id == categoryId);

                if (!categoryExists)
                {
                    _logger.LogWarning(
                        "WARNING | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId} | Motivo: categoria non trovata",
                        ControllerName,
                        nameof(GetProductByCategoryId),
                        categoryId);

                    return NotFound();
                }

                var products = await _db.Products
                    .Where(p => p.CategoryId == categoryId)
                    .Select(p => new
                    {
                        id = p.Id,
                        title = p.Title
                    })
                    .ToListAsync();

                _logger.LogInformation(
                    "Prodotti recuperati | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId} | Count: {Count}",
                    ControllerName,
                    nameof(GetProductByCategoryId),
                    categoryId,
                    products.Count);

                return Json(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "ERROR | Controller: {Controller} | Method: {Method} | CategoryId: {CategoryId}",
                    ControllerName,
                    nameof(GetProductByCategoryId),
                    categoryId);

                throw;
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "END | Controller: {Controller} | Method: {Method} | Duration: {Duration} ms",
                    ControllerName,
                    nameof(GetProductByCategoryId),
                    stopwatch.ElapsedMilliseconds);
            }
        }
    }
}