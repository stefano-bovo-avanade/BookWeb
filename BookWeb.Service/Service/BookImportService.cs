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

        public async Task ImportBooksAsync(string filePath, CancellationToken cancellationToken)
        {
            // Leggiamo i prodotti dall'Excel
            var products = _scanner.ScanExcel(filePath);

            // Rimuoviamo eventuali prodotti con ISBN duplicato nell'Excel
            products = products
                .GroupBy(p => p.ISBN)
                .Select(g => g.First())
                .ToList();

            // Recuperiamo gli ISBN dall'Excel
            var booksISBN = products.Select(p => p.ISBN).ToList();

            // Recuperiamo dal database soltanto gli ISBN già presenti
            var isbnsInDb = await _dbContext.Products
                .Where(b => booksISBN.Contains(b.ISBN))
                .Select(b => b.ISBN)
                .ToListAsync(cancellationToken);

            // Individuiamo gli ISBN mancanti nel database
            var missingISBNs = booksISBN.Except(isbnsInDb).ToList();

            // Selezioniamo i prodotti da importare
            var newProducts = products
                .Where(p => missingISBNs.Contains(p.ISBN))
                .ToList();

            // Aggiungiamo i nuovi prodotti al contesto
            _dbContext.Products.AddRange(newProducts);

            // Salviamo le modifiche nel database
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
