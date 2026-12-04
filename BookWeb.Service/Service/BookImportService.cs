using BookWeb.Service.Context;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookWeb.Service.Service
{
    public class BookImportService
    {
        /*
            Questa sarà la classe che gestirà l'importazione dei libri.

            La sua responsabilità è:
            - Ricevere la lista di prodotti.
            - Verificare quali sono già presenti nel database.
            - Individuare quelli mancanti.
            - Richiedere a Google Books le informazioni e le copertine.
            - Salvare i nuovi prodotti nel database.
         */

        private readonly IConnectionMultiplexer _redis;
        private readonly BookScanner _scanner;
        private readonly ApplicationDbContext _dbContext;

        public BookImportService(
            BookScanner scanner,
            ApplicationDbContext dbContext,
            IConnectionMultiplexer redis)
        {
            _scanner = scanner;
            _dbContext = dbContext;
            _redis = redis; 
        }

        public async Task ImportBooksAsync(string filePath, CancellationToken cancellationToken)
        {
            var products = _scanner.ScanExcel(filePath);

            products = products
                .GroupBy(p => p.ISBN)
                .Select(g => g.First())
                .ToList();

            var booksISBN = products.Select(p => p.ISBN).ToList();

            var isbnsInDb = await _dbContext.Products
                .Where(b => booksISBN.Contains(b.ISBN))
                .Select(b => b.ISBN)
                .ToListAsync(cancellationToken);

            var missingISBNs = booksISBN.Except(isbnsInDb).ToList();

            var newProducts = products
                .Where(p => missingISBNs.Contains(p.ISBN))
                .ToList();

            _dbContext.Products.AddRange(newProducts);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var db = _redis.GetDatabase();
            await db.KeyDeleteAsync("prodotti:all");
        }
    }
}
