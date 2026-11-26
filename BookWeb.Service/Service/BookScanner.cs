using BookWeb.Models.Models;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookWeb.Service.Service
{
    public class BookScanner
    {
        /*
            Questa classe si occupa di leggere il file Excel.

            La sua responsabilità è:
            - Aprire il file.
            - Leggere le righe.
            - Trasformare ogni riga in un oggetto Product.
            - Restituire una lista di prodotti.
            Non deve preoccuparsi di salvare i dati.
         */

        public List<Product> ScanExcel(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Percorso del file non valido.");

            if (!File.Exists(filePath))
                throw new FileNotFoundException("File Excel non trovato.", filePath);

            List<Product> products = new List<Product>();

            using var workbook = new XLWorkbook(filePath);

            var worksheet = workbook.Worksheet("Products");

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                string isbn = row.Cell(1).GetString().Trim();
                string title = row.Cell(2).GetString().Trim();

                if (string.IsNullOrWhiteSpace(isbn))
                    throw new InvalidDataException(
                        $"ISBN mancante alla riga {row.RowNumber()}.");

                if (string.IsNullOrWhiteSpace(title))
                    throw new InvalidDataException(
                        $"Titolo mancante alla riga {row.RowNumber()}.");

                if (!row.Cell(5).TryGetValue<double>(out double listPrice) ||
                    !row.Cell(6).TryGetValue<double>(out double price) ||
                    !row.Cell(7).TryGetValue<double>(out double price50) ||
                    !row.Cell(8).TryGetValue<double>(out double price100))
                {
                    throw new InvalidDataException(
                        $"Uno o più prezzi non sono validi alla riga {row.RowNumber()}.");
                }

                if (!row.Cell(9).TryGetValue<int>(out int categoryId) ||
                    categoryId <= 0)
                {
                    throw new InvalidDataException(
                        $"CategoryId non valido alla riga {row.RowNumber()}.");
                }

                var product = new Product
                {
                    ISBN = isbn,
                    Title = title,
                    Description = row.Cell(3).GetString(),
                    Author = row.Cell(4).GetString(),
                    ListPrice = listPrice,
                    Price = price,
                    Price50 = price50,
                    Price100 = price100,
                    CategoryId = categoryId
                };

                products.Add(product);
            }

            return products;
        }
    }
}
