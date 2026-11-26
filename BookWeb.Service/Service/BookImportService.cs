using BookWeb.Service.Context;
using Microsoft.EntityFrameworkCore;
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


        private readonly BookScanner _scanner;
        private readonly ApplicationDbContext _dbContext;

        public BookImportService(
            BookScanner scanner,
            ApplicationDbContext dbContext)
        {
            _scanner = scanner;
            _dbContext = dbContext;
        }

        public async Task ImportBooksAsync(string filePath)
        {
            var products = _scanner.ScanExcel(filePath);
            var BooksISBN = products.Select(p => p.ISBN).ToList();

            var ISBNsInDb = await _dbContext.Products
                .Where(b => BooksISBN.Contains(b.ISBN))
                .Select(b => b.ISBN)
                .ToListAsync();

            var missingISBNs = BooksISBN.Except(ISBNsInDb).ToList();

            _dbContext.Products.AddRange(products.Where(p => missingISBNs.Contains(p.ISBN)));
            await _dbContext.SaveChangesAsync();
        }
    }
}
