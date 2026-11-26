using BookWeb.Models;
using BookWeb.Models.Models;
using BookWeb.Repository.Repository.IRepository;
using BookWeb.Service.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using StackExchange.Redis;
using System.Diagnostics;

namespace BookWeb.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductRepository _productRepository;
        private readonly IMemoryCache _memoryCache;
        private const string bookListCacheKey = "bookList";
        private readonly IConnectionMultiplexer _redis;
        private readonly BookScanner _bookScanner;

        private const string ControllerName = nameof(HomeController);

        public HomeController(
            ILogger<HomeController> logger,
            IProductRepository productRepository,
            IMemoryCache memoryCache,
            IConnectionMultiplexer redis,
            BookScanner bookScanner)
        {
            _logger = logger;
            _productRepository = productRepository;
            _memoryCache = memoryCache;
            _redis = redis;
            _bookScanner = bookScanner;
        }

      
        public async Task<IActionResult> Index()
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "START | Controller: {ControllerName} | Method: {MethodName}",
                ControllerName,
                nameof(Index));

            _logger.LogInformation(
                "Tentativo di recuperare l'elenco dei libri dalla cache");

            try
            {

                var db = _redis.GetDatabase();
                var key = "prodotti:all";
                var cached = await db.StringGetAsync(key);
                IEnumerable<VProduct> vProducts = new List<VProduct>();

                if (cached.HasValue)
                {
                    _logger.LogInformation("Libri trovati nella cache");
                    vProducts = JsonConvert.DeserializeObject<List<VProduct>>(
                    cached.ToString()
                    ) ?? new List<VProduct>();
                }
                else
                {
                    _logger.LogInformation("Libri non trovati nella cache");
                    // SQL Server -> lista di prodotti C#
                    vProducts = await _productRepository.GetProducts();
                    
                    var json = JsonConvert.SerializeObject(vProducts);

                    await db.StringSetAsync(
                        key,
                        json,
                        TimeSpan.FromMinutes(5)
                    );

                    _logger.LogInformation("Elenco dei libri salvato nella cache");
                }

                ViewBag.Username = User?.Identity?.Name ?? "Guest";

                return View(vProducts);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "ERROR | Controller: {ControllerName} | Method: {MethodName}",
                    ControllerName,
                    nameof(Index));

                throw;
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "END | Controller: {ControllerName} | Method: {MethodName} | Duration: {ElapsedMilliseconds} ms",
                    ControllerName,
                    nameof(Index),
                    stopwatch.ElapsedMilliseconds);
            }
        }

        public async Task<IActionResult> ProductDetail(int productId)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "START | Controller: {ControllerName} | Method: {MethodName} | ProductId: {ProductId}",
                ControllerName,
                nameof(ProductDetail),
                productId);

            try
            {
                var db = _redis.GetDatabase();
                var key = "prodotto:{productId}";
                var cached = await db.StringGetAsync(key);
                Product? product = new Product();

                if (cached.HasValue)
                {
                    _logger.LogInformation("Libro trovato nella cache");
                    product = JsonConvert.DeserializeObject<Product>(cached.ToString());
                }
                else
                {
                    _logger.LogInformation("Libro non trovato nella cache");
                    // SQL Server -> lista di prodotti C#
                    product = await _productRepository.GetProduct(productId);

                    var json = JsonConvert.SerializeObject(product);

                    await db.StringSetAsync(
                        key,
                        json,
                        TimeSpan.FromMinutes(5)
                    );

                    _logger.LogInformation("Libro salvato nella cache");
                }

                if (product == null)
                {
                    _logger.LogWarning(
                        "WARNING | Controller: {ControllerName} | Method: {MethodName} | ProductId: {ProductId} | Product not found",
                        ControllerName,
                        nameof(ProductDetail),
                        productId);

                    return NotFound();
                }

                return View(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "ERROR | Controller: {ControllerName} | Method: {MethodName} | ProductId: {ProductId}",
                    ControllerName,
                    nameof(ProductDetail),
                    productId);

                throw;
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "END | Controller: {ControllerName} | Method: {MethodName} | ProductId: {ProductId} | Duration: {ElapsedMilliseconds} ms",
                    ControllerName,
                    nameof(ProductDetail),
                    productId,
                    stopwatch.ElapsedMilliseconds);
            }
        }

        public IActionResult Privacy()
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "START | Controller: {ControllerName} | Method: {MethodName}",
                ControllerName,
                nameof(Privacy));

            try
            {
                return View();
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "END | Controller: {ControllerName} | Method: {MethodName} | Duration: {ElapsedMilliseconds} ms",
                    ControllerName,
                    nameof(Privacy),
                    stopwatch.ElapsedMilliseconds);
            }
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "START | Controller: {ControllerName} | Method: {MethodName}",
                ControllerName,
                nameof(Error));

            try
            {
                return View(new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id
                        ?? HttpContext.TraceIdentifier
                });
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "END | Controller: {ControllerName} | Method: {MethodName} | Duration: {ElapsedMilliseconds} ms",
                    ControllerName,
                    nameof(Error),
                    stopwatch.ElapsedMilliseconds);
            }
        }

        public IActionResult TestException()
        {
            throw new InvalidOperationException(
                "TEST EXCEPTION APPLICATION INSIGHTS");
        }

        [HttpGet]
        public IActionResult TestNullReference()
        {
            string value = null;

            return Content(value.ToUpper());
        }

        [HttpGet]
        public IActionResult TestInnerException()
        {
            try
            {
                throw new InvalidOperationException(
                    "Errore originale");
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "Errore durante l'elaborazione",
                    ex);
            }
        }

        [HttpGet]
        public IActionResult TestHandledException()
        {
            try
            {
                throw new InvalidOperationException(
                    "Eccezione gestita");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Errore durante la creazione dell'ordine");

                return StatusCode(500);
            }
        }

        //public IActionResult TestExcel()
        //{
        //    var filePath = Path.Combine(
        //        Directory.GetCurrentDirectory(),
        //        "Products_test.xlsx");

        //    var products = _bookScanner.ReadProducts(filePath);

        //    return Json(products);
        //}
    }
}